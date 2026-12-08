using AntecChillControl.Models;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Pages;

public sealed partial class DashboardPage : Page
{
    private bool _initializing = true;

    public DashboardPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        App.Device.SampleReceived -= Device_SampleReceived;
        App.Device.SampleReceived += Device_SampleReceived;
        App.Device.StatusChanged -= Device_StatusChanged;
        App.Device.StatusChanged += Device_StatusChanged;
        App.Device.AlarmTriggered -= Device_AlarmTriggered;
        App.Device.AlarmTriggered += Device_AlarmTriggered;
        App.CpuTemperature.Changed -= CpuTemperature_Changed;
        App.CpuTemperature.Changed += CpuTemperature_Changed;
        App.Settings.Changed -= Settings_Changed;
        App.Settings.Changed += Settings_Changed;

        LoadMode();
        ApplySettingsToLabels();
        UpdateStatus(App.Device.Status);

        var latest = App.Telemetry.Latest;
        if (latest is { } sample)
            ApplySample(sample);

        UpdateStatistics();
        _initializing = false;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Device.SampleReceived -= Device_SampleReceived;
        App.Device.StatusChanged -= Device_StatusChanged;
        App.Device.AlarmTriggered -= Device_AlarmTriggered;
        App.CpuTemperature.Changed -= CpuTemperature_Changed;
        App.Settings.Changed -= Settings_Changed;
    }

    private void Settings_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            ApplySettingsToLabels();
            UpdateStatistics();

            if (App.Telemetry.Latest is { } sample)
                ApplySample(sample);
        });
    }

    private void ApplySettingsToLabels()
    {
        var s = App.Settings.Current;

        TempGauge.Title = ChannelNames.Temp1;
        FanGauge.Title = ChannelNames.Fan1;
        PumpGauge.Title = ChannelNames.Fan2;
        NoiseGauge.Title = ChannelNames.Temp2;

        UpdateTemperatureGauge(s);
        UpdateCpuGauge(s);
    }

    /// Nugget
    private void UpdateTemperatureGauge(AppSettings s)
    {
        TempGauge.Unit = s.TemperatureUnit;

        if (s.Fahrenheit)
        {
            TempGauge.Minimum = 32;
            TempGauge.Maximum = 212;
            TempGauge.WarningThreshold = s.DisplayTemperature(45);
            TempGauge.CriticalThreshold = s.DisplayTemperature(55);
        }
        else
        {
            TempGauge.Minimum = 0;
            TempGauge.Maximum = 100;
            TempGauge.WarningThreshold = 45;
            TempGauge.CriticalThreshold = 55;
        }
    }

    private void UpdateCpuGauge(AppSettings s)
    {
        var celsius = App.CpuTemperature.Celsius;
        var available = celsius is not null;

        CpuCard.Visibility = available ? Visibility.Visible : Visibility.Collapsed;
        CpuColumn.Width = available
            ? new GridLength(1, GridUnitType.Star)
            : new GridLength(0);

        if (celsius is null)
        {
            CpuGauge.Value = double.NaN;
            CpuGauge.Subtitle = string.Empty;
            return;
        }

        CpuGauge.Unit = s.TemperatureUnit;

        if (s.Fahrenheit)
        {
            CpuGauge.Minimum = 32;
            CpuGauge.Maximum = 212;
            CpuGauge.WarningThreshold = s.DisplayTemperature(75);
            CpuGauge.CriticalThreshold = s.DisplayTemperature(90);
        }
        else
        {
            CpuGauge.Minimum = 0;
            CpuGauge.Maximum = 100;
            CpuGauge.WarningThreshold = 75;
            CpuGauge.CriticalThreshold = 90;
        }

        CpuGauge.Value = s.DisplayTemperature(celsius.Value);
        CpuGauge.Subtitle = App.CpuTemperature.Source;
    }

    private void LoadMode()
    {
        var mode = App.Settings.Current.RunningMode;
        ModeCombo.SelectedIndex = Math.Clamp(mode, 0, 2);
        ModeDescription.Text = ModeNames.Description(mode);
    }

    private void ModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || ModeCombo.SelectedItem is not ComboBoxItem item || item.Tag is not string tag)
            return;

        if (!int.TryParse(tag, out var mode))
            return;

        App.Settings.Update(s => s.RunningMode = mode);
        ModeDescription.Text = ModeNames.Description(mode);
        App.Device.RequestSettingsPush();
    }

    private void Device_SampleReceived(object? sender, TelemetrySample sample)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            ApplySample(sample);
            UpdateStatistics();
        });
    }

    private void Device_StatusChanged(object? sender, DeviceStatus status)
    {
        DispatcherQueue.TryEnqueue(() => UpdateStatus(status));
    }

    private void CpuTemperature_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() => UpdateCpuGauge(App.Settings.Current));
    }

    private void Device_AlarmTriggered(object? sender, AlarmEventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            AlarmBar.Title = e.Title;
            AlarmBar.Message = e.Message;
            AlarmBar.Severity = e.Critical ? InfoBarSeverity.Error : InfoBarSeverity.Warning;
            AlarmBar.IsOpen = true;
        });
    }

    private void ApplySample(TelemetrySample sample)
    {
        var s = App.Settings.Current;

        // Guard against a unit switch that happened while this page was not notified (for example right after startup)
        if (TempGauge.Unit != s.TemperatureUnit)
            UpdateTemperatureGauge(s);

        TempGauge.Value = sample.TempFor(s.Fahrenheit);

        FanGauge.Value = sample.FanRpm;
        PumpGauge.Value = sample.PumpRpm;
        NoiseGauge.Value = sample.NoiseDb;
        UpdateCpuGauge(s);

        LastReadingText.Text = sample.Timestamp.ToString("HH:mm:ss");
    }

    private void UpdateStatistics()
    {
        var s = App.Settings.Current;
        var span = TimeSpan.FromMinutes(s.StatisticsMinutes);

        var stats = App.Telemetry.GetStats(span, x => x.LiquidTempC);
        if (stats.HasData)
        {
            TempMinText.Text = $"{s.DisplayTemperature(stats.Min):0.0}{s.TemperatureUnit}";
            TempMaxText.Text = $"{s.DisplayTemperature(stats.Max):0.0}{s.TemperatureUnit}";
            TempAvgText.Text = $"{s.DisplayTemperature(stats.Average):0.0}{s.TemperatureUnit}";
        }
        else
        {
            TempMinText.Text = "—";
            TempMaxText.Text = "—";
            TempAvgText.Text = "—";
        }
    }

    private void UpdateStatus(DeviceStatus status)
    {
        if (status.DemoMode)
        {
            ConnectionBar.Severity = InfoBarSeverity.Informational;
            ConnectionBar.Title = "Demo mode";
            ConnectionBar.Message = "Simulated telemetry is displayed. Disable demo mode in Settings to talk to the real device.";
            ConnectionBar.IsOpen = true;
        }
        else if (status.Bootloader)
        {
            ConnectionBar.Severity = InfoBarSeverity.Warning;
            ConnectionBar.Title = "Firmware update mode";
            ConnectionBar.Message = "The cooler is in bootloader mode. Open the Firmware page to finish the update.";
            ConnectionBar.IsOpen = true;
        }
        else if (status.Connected)
        {
            ConnectionBar.Severity = InfoBarSeverity.Success;
            ConnectionBar.Title = "Connected";
            ConnectionBar.Message = $"Device: {status.DeviceName ?? "ChillControl"}";
            ConnectionBar.IsOpen = true;
        }
        else
        {
            ConnectionBar.Severity = InfoBarSeverity.Warning;
            ConnectionBar.Title = "Cooler not connected";
            ConnectionBar.Message = status.Error ?? "Connect the ChillControl USB cable and make sure the driver is installed.";
            ConnectionBar.IsOpen = true;
        }

        SubtitleText.Text = status.Connected || status.DemoMode
            ? "Live status of your ChillControl cooler."
            : "Waiting for the cooler — the last known values stay on screen.";
    }
}
