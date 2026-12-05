using AntecChillControl.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.UI;

namespace AntecChillControl.Pages;

public sealed partial class GraphsPage : Page
{
    private static readonly Color TempColor = Color.FromArgb(255, 56, 189, 248);
    private static readonly Color FanColor = Color.FromArgb(255, 96, 165, 250);
    private static readonly Color PumpColor = Color.FromArgb(255, 52, 211, 153);

    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private int _windowMinutes = 5;
    private bool _initializing = true;

    public GraphsPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _windowMinutes = Math.Clamp(App.Settings.Current.StatisticsMinutes, 1, 60);
        SelectWindowItem(_windowMinutes);
        _initializing = false;

        App.Device.SampleReceived += Device_SampleReceived;
        _timer.Tick += Timer_Tick;
        _timer.Start();

        Refresh();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Device.SampleReceived -= Device_SampleReceived;
        _timer.Tick -= Timer_Tick;
        _timer.Stop();
    }

    private void SelectWindowItem(int minutes)
    {
        for (var i = 0; i < WindowCombo.Items.Count; i++)
        {
            if (WindowCombo.Items[i] is ComboBoxItem item &&
                item.Tag is string tag &&
                int.TryParse(tag, out var value) &&
                value == minutes)
            {
                WindowCombo.SelectedIndex = i;
                return;
            }
        }

        WindowCombo.SelectedIndex = 1;
        _windowMinutes = 5;
    }

    private void WindowCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || WindowCombo.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
            return;

        if (int.TryParse(tag, out var minutes))
        {
            _windowMinutes = Math.Clamp(minutes, 1, 60);
            Refresh();
        }
    }

    private void Device_SampleReceived(object? sender, TelemetrySample sample)
    {
        DispatcherQueue.TryEnqueue(Refresh);
    }

    private void Timer_Tick(object? sender, object e) => Refresh();

    private void Refresh()
    {
        var s = App.Settings.Current;
        var span = TimeSpan.FromMinutes(_windowMinutes);
        var samples = App.Telemetry.Window(span);
        var now = DateTime.Now;
        var start = now - span;

        var tempPoints = samples
            .Select(x => (x.Timestamp, x.TempFor(s.Fahrenheit)))
            .ToList();

        var tempSeries = new List<ChartSeries>
        {
            new()
            {
                Name = ChannelNames.Temp1,
                Color = TempColor,
                Points = tempPoints
            }
        };

        var tempMin = s.Fahrenheit ? 68.0 : 20.0;
        var tempMax = s.Fahrenheit ? 158.0 : 70.0;

        TempChart.Update(tempSeries, tempMin, tempMax, start, now);

        var rpmSeries = new List<ChartSeries>
        {
            new()
            {
                Name = ChannelNames.Fan1,
                Color = FanColor,
                Points = samples.Select(x => (x.Timestamp, x.FanRpm)).ToList()
            },
            new()
            {
                Name = ChannelNames.Fan2,
                Color = PumpColor,
                Points = samples.Select(x => (x.Timestamp, x.PumpRpm)).ToList()
            }
        };

        RpmChart.Update(rpmSeries, 0, null, start, now);
    }
}
