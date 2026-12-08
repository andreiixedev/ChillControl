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
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        LoadFromSettings();
    }

    private void LoadFromSettings()
    {
        _initializing = true;
        var s = App.Settings.Current;

        SelectTheme(s.Theme);
        FahrenheitToggle.IsOn = s.Fahrenheit;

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

    private void StartupToggle_Toggled(object sender, RoutedEventArgs e)
    {
        if (_initializing)
            return;

        var value = StartupToggle.IsOn;
        Persist(s => s.RunOnStartup = value);
        StartupService.Apply(value);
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
