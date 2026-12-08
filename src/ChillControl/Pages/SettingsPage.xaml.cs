using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using AntecChillControl.Controls;
using AntecChillControl.Models;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace AntecChillControl.Pages;

public sealed partial class SettingsPage : Page
{
    private bool _initializing = true;

    public SettingsPage()
    {
        InitializeComponent();
        NumericInputHelper.EnableClickAwayDeselect(this);
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        LoadFromSettings();
        App.CpuTemperature.Changed += CpuTemperature_Changed;
        UpdateCpuSensorStatus();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.CpuTemperature.Changed -= CpuTemperature_Changed;
    }

    private void CpuTemperature_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(UpdateCpuSensorStatus);
    }

    private void UpdateCpuSensorStatus()
    {
        var cpu = App.CpuTemperature;
        var unit = App.Settings.Current.TemperatureUnit;

        if (cpu.Celsius is not { } celsius)
        {
            CpuSensorStatusText.Text = $"CPU temperature unavailable. {cpu.Status}";
            return;
        }

        var name = string.IsNullOrWhiteSpace(cpu.CpuName) ? string.Empty : $" · {cpu.CpuName}";
        CpuSensorStatusText.Text =
            $"CPU sensor: {App.Settings.Current.DisplayTemperature(celsius):0.0}{unit} via {cpu.Source}{name}";
    }

    private void LoadFromSettings()
    {
        _initializing = true;
        var s = App.Settings.Current;

        SelectTheme(s.Theme);
        FahrenheitToggle.IsOn = s.Fahrenheit;
        SelectTrayTemperature(s.TrayTemperatureSource);

        NotificationsToggle.IsOn = s.NotificationsEnabled;
        NotificationTitleBox.Text = s.NotificationTitle;

        StartupToggle.IsOn = StartupService.IsEnabled() || s.RunOnStartup;
        StartMinimizedToggle.IsOn = s.StartMinimized;
        MinimizeToTrayToggle.IsOn = s.MinimizeToTray;
        CloseToTrayToggle.IsOn = s.CloseToTray;

        DemoToggle.IsOn = s.DemoMode;
        LogToggle.IsOn = s.EnableLog;
        LogIntervalBox.Value = s.LogIntervalSeconds;
        StatsWindowBox.Value = s.StatisticsMinutes;

        PathText.Text = "Settings and logs: " + App.Settings.SettingsDirectory;

        _initializing = false;
        UpdateDriverStatus();
        UpdateCpuSensorStatus();
        UpdatePawnIoStatus();
    }

    private void UpdatePawnIoStatus()
    {
        var version = PawnIoInstaller.InstalledVersion;

        PawnIoStatusText.Text = version is not null
            ? $"PawnIO {version} is installed. CPU temperature is read directly from the processor."
            : "PawnIO is not installed. CPU temperature stays hidden until the driver is downloaded and installed.";
    }

    private void UpdateDriverStatus()
    {
        var status = App.Device.Status;

        DriverStatusText.Text = status.DemoMode
            ? "Demo mode is active, so the USB driver is not used."
            : status.Connected
                ? $"Driver active. Connected device: {status.DeviceName ?? "ChillControl"}."
                : "No device detected. Connect the cooler, then use Install / repair driver if Windows does not recognise it.";
    }

    private static string? GetDriverScriptPath()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Driver", "ChillControlDriver.ps1");
        return File.Exists(path) ? path : null;
    }

    private async Task ShowDriverTextAsync(string title, string text)
    {
        var box = new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(text) ? "No output." : text,
            FontFamily = new FontFamily("Consolas"),
            TextWrapping = TextWrapping.Wrap,
            IsTextSelectionEnabled = true
        };

        var dialog = new ContentDialog
        {
            Title = title,
            Content = new ScrollViewer { Content = box, MaxHeight = 420 },
            CloseButtonText = "Close",
            XamlRoot = XamlRoot
        };

        await dialog.ShowAsync();
    }

    private async Task RunDriverActionAsync(string action, bool elevate)
    {
        var script = GetDriverScriptPath();
        if (script is null)
        {
            await ShowDriverTextAsync("Driver", "The Driver folder is missing next to ChillControl.exe.");
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\" -Action {action}",
            UseShellExecute = true
        };

        if (elevate)
            startInfo.Verb = "runas";

        try
        {
            using var process = Process.Start(startInfo);
            if (process is not null)
                await process.WaitForExitAsync();
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == 1223)
        {
            // The user dismissed the UAC prompt. Fuck U
            return;
        }
        catch (Exception ex)
        {
            await ShowDriverTextAsync("Driver", ex.Message);
            return;
        }

        UpdateDriverStatus();
        App.Device.RequestReconnect();
    }

    private async void InstallDriver_Click(object sender, RoutedEventArgs e)
    {
        await RunDriverActionAsync("Install", elevate: true);
    }

    private async void UninstallDriver_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = "Uninstall the USB driver?",
            Content = "The cooler will stop working until the driver is installed again. Reconnect the device afterwards.",
            PrimaryButtonText = "Uninstall",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };

        if (await dialog.ShowAsync() != ContentDialogResult.Primary)
            return;

        await RunDriverActionAsync("Uninstall", elevate: true);
    }

    private async void CheckDriver_Click(object sender, RoutedEventArgs e)
    {
        var script = GetDriverScriptPath();
        if (script is null)
        {
            await ShowDriverTextAsync("Driver", "The Driver folder is missing next to ChillControl.exe.");
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -ExecutionPolicy Bypass -File \"{script}\" -Action Check",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                await ShowDriverTextAsync("Driver", "Could not start PowerShell.");
                return;
            }

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync();

            var output = await outputTask;
            var error = await errorTask;
            var text = string.IsNullOrWhiteSpace(error) ? output : output + Environment.NewLine + error;

            await ShowDriverTextAsync("Driver status", text.Trim());
        }
        catch (Exception ex)
        {
            await ShowDriverTextAsync("Driver", ex.Message);
        }
    }

    private async void InstallPawnIo_Click(object sender, RoutedEventArgs e)
    {
        InstallPawnIoButton.IsEnabled = false;
        PawnIoProgress.Visibility = Visibility.Visible;
        PawnIoStatusText.Text = "Preparing the PawnIO driver...";

        var progress = new Progress<string>(text => PawnIoStatusText.Text = text);
        var result = await PawnIoInstaller.InstallAsync(progress);

        PawnIoProgress.Visibility = Visibility.Collapsed;
        InstallPawnIoButton.IsEnabled = true;
        UpdatePawnIoStatus();

        if (!result.Success)
        {
            await ShowDriverTextAsync("CPU sensor driver", result.Message);
            return;
        }

        App.CpuTemperature.Retry();
        UpdateCpuSensorStatus();
        await ShowDriverTextAsync("CPU sensor driver", result.Message);
    }

    private async void CheckPawnIo_Click(object sender, RoutedEventArgs e)
    {
        var version = PawnIoInstaller.InstalledVersion;
        var unit = App.Settings.Current.TemperatureUnit;
        var cpu = App.CpuTemperature;

        var lines = new List<string>
        {
            version is not null
                ? $"PawnIO driver: installed (version {version})."
                : "PawnIO driver: not installed.",
            $"CPU sensor: {cpu.Status}"
        };

        if (cpu.Celsius is { } celsius)
        {
            var name = string.IsNullOrWhiteSpace(cpu.CpuName) ? string.Empty : $" · {cpu.CpuName}";
            lines.Add(
                $"Current reading: {App.Settings.Current.DisplayTemperature(celsius):0.0}{unit} " +
                $"via {cpu.Source}{name}.");
        }

        await ShowDriverTextAsync("CPU sensor driver", string.Join(Environment.NewLine, lines));
    }

    private void SelectTheme(string theme)
    {
        for (var i = 0; i < ThemeCombo.Items.Count; i++)
        {
            if (ThemeCombo.Items[i] is ComboBoxItem item && item.Tag as string == theme)
            {
                ThemeCombo.SelectedIndex = i;
                return;
            }
        }

        ThemeCombo.SelectedIndex = 0;
    }

    private void SelectTrayTemperature(string source)
    {
        for (var i = 0; i < TrayTempCombo.Items.Count; i++)
        {
            if (TrayTempCombo.Items[i] is ComboBoxItem item &&
                string.Equals(item.Tag as string, source, StringComparison.OrdinalIgnoreCase))
            {
                TrayTempCombo.SelectedIndex = i;
                return;
            }
        }

        TrayTempCombo.SelectedIndex = 0;
    }

    private void Persist(Action<AppSettings> mutate)
    {
        App.Settings.Update(mutate);
        App.Device.RequestSettingsPush();
    }

    private void ShowSaved()
    {
        SavedBar.IsOpen = true;
    }

    private void ThemeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || ThemeCombo.SelectedItem is not ComboBoxItem item || item.Tag is not string theme)
            return;

        Persist(s => s.Theme = theme);
        App.ApplyTheme();
        ShowSaved();
    }

    private void FahrenheitToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = FahrenheitToggle.IsOn;
        Persist(s => s.Fahrenheit = value);
        ShowSaved();
    }

    private void TrayTempCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_initializing || TrayTempCombo.SelectedItem is not ComboBoxItem item || item.Tag is not string source)
            return;

        Persist(s => s.TrayTemperatureSource = source);
        ShowSaved();
    }

    private void NotificationsToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = NotificationsToggle.IsOn;
        Persist(s => s.NotificationsEnabled = value);
        ShowSaved();
    }

    private void NotificationTitleBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var title = (NotificationTitleBox.Text ?? string.Empty).Trim();
        if (title.Length == 0)
        {
            title = "ChillControl";
            NotificationTitleBox.Text = title;
        }

        Persist(s => s.NotificationTitle = title);
        ShowSaved();
    }

    private async void TestNotification_Click(object sender, RoutedEventArgs e)
    {
        var settings = App.Settings.Current;
        var title = string.IsNullOrWhiteSpace(settings.NotificationTitle)
            ? "ChillControl"
            : settings.NotificationTitle.Trim();

        var shown = App.Notifications.Show(
            $"{title} test notification",
            "Liquid temperature, fan and pump alarms will appear like this.");

        if (shown)
            return;

        var dialog = new ContentDialog
        {
            Title = "Windows notifications are unavailable",
            Content = "Windows did not accept the notification. Check Settings → System → Notifications " +
                      "for ChillControl and try again. Alarm balloons in the notification area still work.",
            CloseButtonText = "Close",
            XamlRoot = XamlRoot
        };

        await dialog.ShowAsync();
    }

    private void StartupToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = StartupToggle.IsOn;
        Persist(s => s.RunOnStartup = value);

        if (!StartupService.Apply(value))
        {
            _initializing = true;
            StartupToggle.IsOn = !value;
            _initializing = false;
            Persist(s => s.RunOnStartup = !value);
            _ = ShowDriverTextAsync("Startup",
                "ChillControl could not update the logon task. Run the application as administrator " +
                "and try again.");
            return;
        }

        ShowSaved();
    }

    private void StartMinimizedToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = StartMinimizedToggle.IsOn;
        Persist(s => s.StartMinimized = value);
        ShowSaved();
    }

    private void MinimizeToTrayToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = MinimizeToTrayToggle.IsOn;
        Persist(s => s.MinimizeToTray = value);
        ShowSaved();
    }

    private void CloseToTrayToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = CloseToTrayToggle.IsOn;
        Persist(s => s.CloseToTray = value);
        ShowSaved();
    }

    private void DemoToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = DemoToggle.IsOn;
        Persist(s => s.DemoMode = value);
        App.Device.RequestReconnect();
        ShowSaved();
    }

    private void LogToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = LogToggle.IsOn;
        Persist(s => s.EnableLog = value);
        ShowSaved();
    }

    private void LogIntervalBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.LogIntervalSeconds = (int)Math.Round(args.NewValue));
        ShowSaved();
    }

    private void StatsWindowBox_ValueChanged(NumericBox sender, NumericBoxValueChangedEventArgs args)
    {
        if (_initializing || double.IsNaN(args.NewValue))
            return;

        Persist(s => s.StatisticsMinutes = (int)Math.Round(args.NewValue));
        ShowSaved();
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"\"{App.Settings.SettingsDirectory}\"",
                UseShellExecute = true
            });
        }
        catch
        {
            // Ignore.
        }
    }

    private async void ResetSettings_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new ContentDialog
        {
            Title = "Reset all settings?",
            Content = "This restores the default names, alarms, lighting and window behaviour. The telemetry log files are kept.",
            PrimaryButtonText = "Reset",
            CloseButtonText = "Cancel",
            DefaultButton = ContentDialogButton.Close,
            XamlRoot = XamlRoot
        };

        var result = await dialog.ShowAsync();
        if (result != ContentDialogResult.Primary)
            return;

        App.Settings.ResetToDefaults();
        App.ApplyTheme();
        App.Device.RequestSettingsPush();
        App.Device.RequestReconnect();

        LoadFromSettings();
        ShowSaved();
    }
}
