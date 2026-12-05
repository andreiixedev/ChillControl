using AntecChillControl.Controls;
using AntecChillControl.Models;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Pages;

public sealed partial class TemperaturePage : Page
{
    private bool _initializing = true;

    public TemperaturePage()
    {
        InitializeComponent();
        NumericInputHelper.EnableClickAwayDeselect(this);
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        LoadSettings();
        App.Device.SampleReceived += Device_SampleReceived;

        if (App.Telemetry.Latest is { } sample)
            ApplySample(sample);

        UpdateStatistics();
        _initializing = false;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Device.SampleReceived -= Device_SampleReceived;
    }

    private void LoadSettings()
    {
        var s = App.Settings.Current;

        FahrenheitToggle.IsOn = s.Fahrenheit;
        TempAlarmToggle.IsOn = s.Temp1AlarmEnabled;
        TempThresholdBox.Value = s.Temp1AlarmThreshold;
        TempToleranceBox.Value = s.Temp1AlarmTolerance;
        TrayTempToggle.IsOn = s.Temp1ShowInTray;

        WindowText.Text = $"Window: {s.StatisticsMinutes} minute{(s.StatisticsMinutes == 1 ? string.Empty : "s")}";
        UpdateUnits(s);
    }

    private void UpdateUnits(AppSettings s)
    {
        TempGauge.Unit = s.TemperatureUnit;
        TempGauge.Title = ChannelNames.Temp1;

        if (s.Fahrenheit)
        {
            TempGauge.Minimum = 32;
            TempGauge.Maximum = 212;
            TempGauge.WarningThreshold = s.DisplayTemperature(45);
            TempGauge.CriticalThreshold = s.DisplayTemperature(55);
            TempThresholdBox.Header = "Threshold (°F)";
            TempThresholdBox.Minimum = 68;
            TempThresholdBox.Maximum = 158;
        }
        else
        {
            TempGauge.Minimum = 0;
            TempGauge.Maximum = 100;
            TempGauge.WarningThreshold = 45;
            TempGauge.CriticalThreshold = 55;
            TempThresholdBox.Header = "Threshold (°C)";
            TempThresholdBox.Minimum = 20;
            TempThresholdBox.Maximum = 70;
        }

        TempThresholdBox.Value = s.DisplayTemperature(s.Temp1AlarmThreshold);
    }

    private void Device_SampleReceived(object? sender, TelemetrySample sample)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            ApplySample(sample);
            UpdateStatistics();
        });
    }

    private void ApplySample(TelemetrySample sample)
    {
        var s = App.Settings.Current;
        TempGauge.Value = sample.TempFor(s.Fahrenheit);
    }

    private void UpdateStatistics()
    {
        var s = App.Settings.Current;
        var stats = App.Telemetry.GetStats(TimeSpan.FromMinutes(s.StatisticsMinutes), x => x.LiquidTempC);

        if (stats.HasData)
        {
            MinText.Text = $"{s.DisplayTemperature(stats.Min):0.0}{s.TemperatureUnit}";
            MaxText.Text = $"{s.DisplayTemperature(stats.Max):0.0}{s.TemperatureUnit}";
            AvgText.Text = $"{s.DisplayTemperature(stats.Average):0.0}{s.TemperatureUnit}";
        }
        else
        {
            MinText.Text = "—";
            MaxText.Text = "—";
            AvgText.Text = "—";
        }
    }

    private void Persist(Action<AppSettings> mutate)
    {
        App.Settings.Update(mutate);
        App.Device.RequestSettingsPush();
    }

    private void FahrenheitToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = FahrenheitToggle.IsOn;
        Persist(s => s.Fahrenheit = value);
        UpdateUnits(App.Settings.Current);
        UpdateStatistics();

        if (App.Telemetry.Latest is { } sample)
            ApplySample(sample);
    }

    private void TempAlarmToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = TempAlarmToggle.IsOn;
        Persist(s => s.Temp1AlarmEnabled = value);
    }

    private void TempThresholdBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        var s = App.Settings.Current;
        var celsius = (int)Math.Round(s.ToCelsius(args.NewValue));
        Persist(x => x.Temp1AlarmThreshold = Math.Clamp(celsius, 20, 70));
    }

    private void TempToleranceBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.Temp1AlarmTolerance = (int)Math.Round(args.NewValue));
    }

    private void TrayTempToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = TrayTempToggle.IsOn;
        Persist(s => s.Temp1ShowInTray = value);
    }
}
