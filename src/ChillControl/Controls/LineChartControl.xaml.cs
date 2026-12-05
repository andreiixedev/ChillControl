using System.Globalization;
using AntecChillControl.Models;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace AntecChillControl.Controls;

/// Lightweight Design modern :]
public sealed partial class LineChartControl : UserControl
{
    private IReadOnlyList<ChartSeries> _series = Array.Empty<ChartSeries>();
    private double? _yMin;
    private double? _yMax;
    private DateTime? _xMin;
    private DateTime? _xMax;
    private bool _showLegend = true;

    public LineChartControl()
    {
        InitializeComponent();
        Loaded += (_, _) => Render();
    }

    public bool ShowLegend
    {
        get => _showLegend;
        set
        {
            _showLegend = value;
            if (LegendPanel is not null)
                LegendPanel.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
        }
    }

    public void Update(
        IReadOnlyList<ChartSeries> series,
        double? yMin = null,
        double? yMax = null,
        DateTime? xMin = null,
        DateTime? xMax = null)
    {
        _series = series;
        _yMin = yMin;
        _yMax = yMax;
        _xMin = xMin;
        _xMax = xMax;
        Render();
    }

    public void Clear()
    {
        _series = Array.Empty<ChartSeries>();
        Render();
    }

    private void PlotCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => Render();

    private void Render()
    {
        if (PlotCanvas is null || LegendPanel is null)
            return;

        UpdateLegend();

        var width = PlotCanvas.ActualWidth;
        var height = PlotCanvas.ActualHeight;
        if (width < 40 || height < 40)
            return;

        PlotCanvas.Children.Clear();

        var allPoints = _series
            .SelectMany(s => s.Points)
            .Where(p => !double.IsNaN(p.Value))
            .ToList();

        if (allPoints.Count == 0)
        {
            var waiting = new TextBlock
            {
                Text = "Waiting for telemetry…",
                FontSize = 12,
                Foreground = ThemeBrush("TextFillColorTertiaryBrush", Colors.Gray)
            };
            Canvas.SetLeft(waiting, 12);
            Canvas.SetTop(waiting, 12);
            PlotCanvas.Children.Add(waiting);
            return;
        }

        var x0 = _xMin ?? allPoints.Min(p => p.Time);
        var x1 = _xMax ?? allPoints.Max(p => p.Time);
        if (x1 <= x0)
            x1 = x0.AddMinutes(1);

        double y0, y1;
        if (_yMin.HasValue && _yMax.HasValue)
        {
            y0 = _yMin.Value;
            y1 = _yMax.Value;
        }
        else
        {
            y0 = allPoints.Min(p => p.Value);
            y1 = allPoints.Max(p => p.Value);
            if (y1 - y0 < 1e-6)
            {
                y0 -= 1;
                y1 += 1;
            }
            else
            {
                var padding = (y1 - y0) * 0.12;
                y0 -= padding;
                y1 += padding;
            }
        }

        if (y1 <= y0)
            y1 = y0 + 1;

        const double left = 48;
        const double right = 12;
        const double top = 8;
        const double bottom = 26;
        var plotWidth = Math.Max(10, width - left - right);
        var plotHeight = Math.Max(10, height - top - bottom);

        double X(DateTime time) =>
            left + (time - x0).TotalSeconds / (x1 - x0).TotalSeconds * plotWidth;

        double Y(double value) =>
            top + (1 - (value - y0) / (y1 - y0)) * plotHeight;

        var gridBrush = ThemeBrush("DividerStrokeColorDefaultBrush", Color.FromArgb(40, 128, 128, 128));
        var labelBrush = ThemeBrush("TextFillColorTertiaryBrush", Colors.Gray);

        // Horizontal grid + value labels.
        var yFormat = (y1 - y0) >= 200 ? "0" : (y1 - y0) >= 20 ? "0.#" : "0.0";
        for (var i = 0; i <= 4; i++)
        {
            var y = top + plotHeight * i / 4.0;
            var value = y1 - (y1 - y0) * i / 4.0;

            AddLine(left, y, left + plotWidth, y, gridBrush, 1);
            AddText(value.ToString(yFormat, CultureInfo.CurrentCulture), 0, y - 8, 42, labelBrush, 11, TextAlignment.Right);
        }

        // Vertical grid + time labels.
        var span = x1 - x0;
        var format = span.TotalMinutes < 10 ? "HH:mm:ss" : "HH:mm";
        for (var i = 0; i <= 3; i++)
        {
            var x = left + plotWidth * i / 3.0;
            var time = x0 + TimeSpan.FromTicks((long)(span.Ticks * i / 3.0));

            AddLine(x, top, x, top + plotHeight, gridBrush, 1);
            AddText(time.ToString(format), x - 30, top + plotHeight + 6, 60, labelBrush, 11, TextAlignment.Center);
        }

        // Series. The simsons
        foreach (var series in _series)
        {
            var brush = new SolidColorBrush(series.Color);
            var polyline = new Polyline
            {
                Stroke = brush,
                StrokeThickness = 2.5,
                StrokeLineJoin = PenLineJoin.Round
            };

            foreach (var point in series.Points)
            {
                if (double.IsNaN(point.Value))
                    continue;
                polyline.Points.Add(new Point(X(point.Time), Y(point.Value)));
            }

            if (polyline.Points.Count >= 2)
            {
                PlotCanvas.Children.Add(polyline);
            }
            else if (polyline.Points.Count == 1)
            {
                var dot = new Ellipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = brush
                };
                Canvas.SetLeft(dot, polyline.Points[0].X - 3);
                Canvas.SetTop(dot, polyline.Points[0].Y - 3);
                PlotCanvas.Children.Add(dot);
            }
        }
    }

    private void UpdateLegend()
    {
        LegendPanel.Children.Clear();
        LegendPanel.Visibility = _showLegend && _series.Count > 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        if (!_showLegend)
            return;

        foreach (var series in _series)
        {
            var item = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 6,
                VerticalAlignment = VerticalAlignment.Center
            };

            item.Children.Add(new Border
            {
                Width = 10,
                Height = 10,
                CornerRadius = new CornerRadius(3),
                Background = new SolidColorBrush(series.Color)
            });

            item.Children.Add(new TextBlock
            {
                Text = series.Name,
                FontSize = 12,
                Foreground = ThemeBrush("TextFillColorSecondaryBrush", Colors.Gray)
            });

            LegendPanel.Children.Add(item);
        }
    }

    private void AddLine(double x1, double y1, double x2, double y2, Brush brush, double thickness)
    {
        PlotCanvas.Children.Add(new Line
        {
            X1 = x1,
            Y1 = y1,
            X2 = x2,
            Y2 = y2,
            Stroke = brush,
            StrokeThickness = thickness
        });
    }

    private void AddText(
        string text,
        double x,
        double y,
        double width,
        Brush brush,
        double fontSize,
        TextAlignment alignment)
    {
        var block = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            Foreground = brush,
            Width = width,
            TextAlignment = alignment
        };

        Canvas.SetLeft(block, x);
        Canvas.SetTop(block, y);
        PlotCanvas.Children.Add(block);
    }

    private static Brush ThemeBrush(string key, Color fallback)
    {
        try
        {
            if (Application.Current.Resources[key] is Brush brush)
                return brush;
        }
        catch
        {
            // Fall through to the fixed colour.
        }

        return new SolidColorBrush(fallback);
    }
}
