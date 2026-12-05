using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Windows.Foundation;
using Windows.UI;

namespace AntecChillControl.Controls;

public sealed partial class GaugeControl : UserControl
{
    private static readonly Brush FallbackAccent =
        new SolidColorBrush(Color.FromArgb(255, 56, 189, 248));

    private static readonly Brush WarnBrush =
        new SolidColorBrush(Color.FromArgb(255, 245, 158, 11));

    private static readonly Brush CriticalBrush =
        new SolidColorBrush(Color.FromArgb(255, 239, 68, 68));

    public GaugeControl()
    {
        InitializeComponent();
        Loaded += (_, _) => Redraw();
    }

    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(GaugeControl),
        new PropertyMetadata(string.Empty, OnVisualChanged));

    public static readonly DependencyProperty SubtitleProperty = DependencyProperty.Register(
        nameof(Subtitle), typeof(string), typeof(GaugeControl),
        new PropertyMetadata(string.Empty, OnVisualChanged));

    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit), typeof(string), typeof(GaugeControl),
        new PropertyMetadata(string.Empty, OnVisualChanged));

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(double), typeof(GaugeControl),
        new PropertyMetadata(double.NaN, OnVisualChanged));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum), typeof(double), typeof(GaugeControl),
        new PropertyMetadata(0.0, OnVisualChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum), typeof(double), typeof(GaugeControl),
        new PropertyMetadata(100.0, OnVisualChanged));

    public static readonly DependencyProperty ValueFormatProperty = DependencyProperty.Register(
        nameof(ValueFormat), typeof(string), typeof(GaugeControl),
        new PropertyMetadata("0.0", OnVisualChanged));

    public static readonly DependencyProperty AccentBrushProperty = DependencyProperty.Register(
        nameof(AccentBrush), typeof(Brush), typeof(GaugeControl),
        new PropertyMetadata(null, OnVisualChanged));

    public static readonly DependencyProperty WarningThresholdProperty = DependencyProperty.Register(
        nameof(WarningThreshold), typeof(double), typeof(GaugeControl),
        new PropertyMetadata(double.NaN, OnVisualChanged));

    public static readonly DependencyProperty CriticalThresholdProperty = DependencyProperty.Register(
        nameof(CriticalThreshold), typeof(double), typeof(GaugeControl),
        new PropertyMetadata(double.NaN, OnVisualChanged));

    public static readonly DependencyProperty ShowValueProperty = DependencyProperty.Register(
        nameof(ShowValue), typeof(bool), typeof(GaugeControl),
        new PropertyMetadata(true, OnVisualChanged));

    public string Title { get => (string)GetValue(TitleProperty); set => SetValue(TitleProperty, value); }
    public string Subtitle { get => (string)GetValue(SubtitleProperty); set => SetValue(SubtitleProperty, value); }
    public string Unit { get => (string)GetValue(UnitProperty); set => SetValue(UnitProperty, value); }
    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }
    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }
    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }
    public string ValueFormat { get => (string)GetValue(ValueFormatProperty); set => SetValue(ValueFormatProperty, value); }
    public Brush? AccentBrush { get => (Brush?)GetValue(AccentBrushProperty); set => SetValue(AccentBrushProperty, value); }
    public double WarningThreshold { get => (double)GetValue(WarningThresholdProperty); set => SetValue(WarningThresholdProperty, value); }
    public double CriticalThreshold { get => (double)GetValue(CriticalThresholdProperty); set => SetValue(CriticalThresholdProperty, value); }
    public bool ShowValue { get => (bool)GetValue(ShowValueProperty); set => SetValue(ShowValueProperty, value); }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((GaugeControl)d).Redraw();

    private void Plot_SizeChanged(object sender, SizeChangedEventArgs e) => Redraw();

    private void Redraw()
    {
        if (TitleText is null || Plot is null)
            return;

        TitleText.Text = Title ?? string.Empty;
        SubtitleText.Text = Subtitle ?? string.Empty;
        UnitText.Text = Unit ?? string.Empty;
        UnitText.Visibility = string.IsNullOrEmpty(Unit) ? Visibility.Collapsed : Visibility.Visible;

        var width = Plot.ActualWidth;
        var height = Plot.ActualHeight;
        if (width < 20 || height < 20)
            return;

        var centerX = width / 2.0;
        var centerY = height / 2.0;
        var radius = Math.Max(10, Math.Min(width, height) / 2.0 - 14);
        const double startAngle = 135;
        const double sweepAngle = 270;

        TrackPath.Data = BuildArc(centerX, centerY, radius, startAngle, sweepAngle);

        var minimum = Minimum;
        var maximum = Maximum;
        var range = maximum - minimum;
        var normalized = double.IsNaN(Value) || range <= 0
            ? 0
            : Math.Clamp((Value - minimum) / range, 0, 1);

        if (normalized > 0.001)
        {
            ValuePath.Visibility = Visibility.Visible;
            ValuePath.Data = BuildArc(centerX, centerY, radius, startAngle, sweepAngle * normalized);
            ValuePath.Stroke = PickBrush();
        }
        else
        {
            ValuePath.Visibility = Visibility.Collapsed;
        }

        CenterPanel.Visibility = ShowValue ? Visibility.Visible : Visibility.Collapsed;
        ValueText.Visibility = ShowValue ? Visibility.Visible : Visibility.Collapsed;
        ValueText.FontSize = Math.Clamp(radius * 0.52, 18, 48);
        ValueText.Text = double.IsNaN(Value)
            ? "—"
            : Value.ToString(ValueFormat, CultureInfo.CurrentCulture);
    }

    private Brush PickBrush()
    {
        if (!double.IsNaN(CriticalThreshold) && Value >= CriticalThreshold)
            return CriticalBrush;
        if (!double.IsNaN(WarningThreshold) && Value >= WarningThreshold)
            return WarnBrush;
        return AccentBrush ?? FallbackAccent;
    }

    private static PathGeometry BuildArc(
        double centerX,
        double centerY,
        double radius,
        double startAngle,
        double sweepAngle)
    {
        var start = Polar(centerX, centerY, radius, startAngle);
        var end = Polar(centerX, centerY, radius, startAngle + sweepAngle);

        var figure = new PathFigure
        {
            StartPoint = start,
            IsClosed = false,
            IsFilled = false
        };

        figure.Segments.Add(new ArcSegment
        {
            Point = end,
            Size = new Size(radius, radius),
            SweepDirection = SweepDirection.Clockwise,
            IsLargeArc = Math.Abs(sweepAngle) > 180
        });

        var geometry = new PathGeometry();
        geometry.Figures.Add(figure);
        return geometry;
    }

    private static Point Polar(double centerX, double centerY, double radius, double angleDegrees)
    {
        var radians = angleDegrees * Math.PI / 180.0;
        return new Point(
            centerX + radius * Math.Cos(radians),
            centerY + radius * Math.Sin(radians));
    }
}
