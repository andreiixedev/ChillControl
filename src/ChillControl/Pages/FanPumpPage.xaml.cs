using AntecChillControl.Controls;
using AntecChillControl.Models;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Pages;

public sealed partial class FanPumpPage : Page
{
    private bool _initializing = true;

    public FanPumpPage()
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

        _initializing = false;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Device.SampleReceived -= Device_SampleReceived;
    }

    private void LoadSettings()
    {
        var s = App.Settings.Current;

        FanAlarmToggle.IsOn = s.Fan1AlarmEnabled;
        FanThresholdBox.Value = s.Fan1AlarmThreshold;
        FanToleranceBox.Value = s.Fan1AlarmTolerance;

        PumpAlarmToggle.IsOn = s.Fan2AlarmEnabled;
        PumpThresholdBox.Value = s.Fan2AlarmThreshold;
        PumpToleranceBox.Value = s.Fan2AlarmTolerance;

        ModeCombo.SelectedIndex = Math.Clamp(s.RunningMode, 0, 2);
        SetpointBox.Value = s.SetpointCelsius;
        SensorInputBox.Value = s.SensorInputCelsius;

        FanGauge.Title = ChannelNames.Fan1;
        PumpGauge.Title = ChannelNames.Fan2;
    }

    private void Device_SampleReceived(object? sender, TelemetrySample sample)
    {
        DispatcherQueue.TryEnqueue(() => ApplySample(sample));
    }

    private void ApplySample(TelemetrySample sample)
    {
        FanGauge.Value = sample.FanRpm;
        PumpGauge.Value = sample.PumpRpm;
    }

    private void Persist(Action<AppSettings> mutate)
    {
        App.Settings.Update(mutate);
        App.Device.RequestSettingsPush();
    }

    private void FanAlarmToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = FanAlarmToggle.IsOn;
        Persist(s => s.Fan1AlarmEnabled = value);
    }

    private void PumpAlarmToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = PumpAlarmToggle.IsOn;
        Persist(s => s.Fan2AlarmEnabled = value);
    }

    private void FanThresholdBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.Fan1AlarmThreshold = (int)Math.Round(args.NewValue));
    }

    private void FanToleranceBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.Fan1AlarmTolerance = (int)Math.Round(args.NewValue));
    }

    private void PumpThresholdBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.Fan2AlarmThreshold = (int)Math.Round(args.NewValue));
    }

    private void PumpToleranceBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.Fan2AlarmTolerance = (int)Math.Round(args.NewValue));
    }

    private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || ModeCombo.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
            return;

        if (!int.TryParse(tag, out var mode))
            return;

        Persist(s => s.RunningMode = mode);
    }

    private void SetpointBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.SetpointCelsius = (int)Math.Round(args.NewValue));
    }

    private void SensorInputBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.SensorInputCelsius = (int)Math.Round(args.NewValue));
    }
}
