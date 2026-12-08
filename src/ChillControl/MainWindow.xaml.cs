using System.Globalization;
using AntecChillControl.Models;
using AntecChillControl.Pages;
using AntecChillControl.Services;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Graphics;
using Windows.UI;
using WinRT.Interop;

namespace AntecChillControl;

public sealed partial class MainWindow : Window
{
    private readonly TrayIcon _tray;
    private readonly Dictionary<string, Type> _pages = new()
    {
        ["dashboard"] = typeof(DashboardPage),
        ["fan"] = typeof(FanPumpPage),
        ["temperature"] = typeof(TemperaturePage),
        ["graphs"] = typeof(GraphsPage),
        ["lighting"] = typeof(LightingPage),
        ["system"] = typeof(SystemInfoPage),
        ["firmware"] = typeof(FirmwarePage),
        ["settings"] = typeof(SettingsPage),
        ["about"] = typeof(AboutPage)
    };

    private bool _exiting;
    private bool _hiddenToTray;
    private string _currentTag = string.Empty;
    private bool _suppressSelection;
    private bool _shutdown;
    private long _lastTraySwap;
    private bool _trayShowCpu = true;

    public MainWindow(bool startHidden)
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(TitleBar);
        Title = "ChillControl";

        var hwnd = WindowNative.GetWindowHandle(this);
        AppWindow.Title = "ChillControl";
        AppWindow.Resize(new SizeInt32(1180, 820));

        try
        {
            var display = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary);
            var work = display.WorkArea;
            AppWindow.Move(new PointInt32(
                work.X + Math.Max(0, (work.Width - 1180) / 2),
                work.Y + Math.Max(0, (work.Height - 820) / 2)));
        }
        catch
        {
            // Centering is cosmetic.
        }

        TrySetWindowIcon();

        AppWindow.Closing += AppWindow_Closing;

        _tray = new TrayIcon(hwnd, "ChillControl", Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico"));
        _tray.OpenRequested += (_, _) => ShowFromTray();
        _tray.ExitRequested += (_, _) => ExitApplication();
        _tray.MinimizeRequested += (_, _) => HideToTray();
        _tray.DeviceChanged += (_, _) => App.Current.Device.RequestReconnect();

        _lastTraySwap = Environment.TickCount64;

        var app = App.Current;
        app.Device.StatusChanged += Device_StatusChanged;
        app.Device.SampleReceived += Device_SampleReceived;
        app.Device.AlarmTriggered += Device_AlarmTriggered;
        app.Settings.Changed += Settings_Changed;
        app.CpuTemperature.Changed += CpuTemperature_Changed;

        Nav.SelectedItem = Nav.MenuItems[0];
        Navigate("dashboard");
        UpdateStatus(app.Device.Status);
        UpdateTrayTooltip(app.Telemetry.Latest);
        UpdateTrayTemperature(app.Telemetry.Latest);

        if (startHidden)
            HideToTray();
    }

    private void TrySetWindowIcon()
    {
        try
        {
            var icon = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
            if (File.Exists(icon))
                AppWindow.SetIcon(icon);
        }
        catch
        {
            // The window icon is cosmetic. AHHHHHHHHHHHHHHHHHHHH
        }
    }

    private void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        if (_exiting)
            return;

        if (App.Current.Settings.Current.CloseToTray)
        {
            args.Cancel = true;
            HideToTray();
        }
        else
        {
            Shutdown();
        }
    }

    public void HideToTray()
    {
        if (_hiddenToTray)
            return;

        _hiddenToTray = true;
        AppWindow.Hide();
    }

    public void ShowFromTray()
    {
        _hiddenToTray = false;
        AppWindow.Show();
        Activate();
        NativeWindowHelpers.BringToFront(this);
    }

    private void ExitApplication()
    {
        _exiting = true;
        Shutdown();
        Close();
    }

    private void Shutdown()
    {
        if (_shutdown)
            return;

        _shutdown = true;

        try
        {
            App.Current.Device.Stop();
        }
        catch
        {
            // Shutdown. That's it
        }

        try
        {
            App.Current.CpuTemperature.Stop();
            App.Current.Notifications.Dispose();
        }
        catch
        {
            // Shutdown is best effort.
        }

        _tray.Dispose();
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (_suppressSelection)
            return;

        if (args.SelectedItem is NavigationViewItem item && item.Tag is string tag)
            Navigate(tag);
    }

    private void Navigate(string tag)
    {
        if (tag == _currentTag)
            return;

        if (!_pages.TryGetValue(tag, out var pageType))
            return;

        _currentTag = tag;
        ContentFrame.Navigate(pageType);

        _suppressSelection = true;
        var target = FindItem(tag);
        if (target is not null && !ReferenceEquals(Nav.SelectedItem, target))
            Nav.SelectedItem = target;
        _suppressSelection = false;
    }

    private NavigationViewItem? FindItem(string tag)
    {
        foreach (var item in Nav.MenuItems)
        {
            if (item is NavigationViewItem nav && nav.Tag as string == tag)
                return nav;
        }

        foreach (var item in Nav.FooterMenuItems)
        {
            if (item is NavigationViewItem nav && nav.Tag as string == tag)
                return nav;
        }

        return null;
    }

    private void Device_StatusChanged(object? sender, DeviceStatus status)
    {
        DispatcherQueue.TryEnqueue(() => UpdateStatus(status));
    }

    private void Device_SampleReceived(object? sender, TelemetrySample sample)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            UpdateTrayTooltip(sample);
            UpdateTrayTemperature(sample);
        });
    }

    private void CpuTemperature_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            var sample = App.Current.Telemetry.Latest;
            UpdateTrayTooltip(sample);
            UpdateTrayTemperature(sample);
        });
    }

    private void Settings_Changed(object? sender, EventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            _lastTraySwap = Environment.TickCount64;
            _trayShowCpu = true;
            var sample = App.Current.Telemetry.Latest;
            UpdateTrayTooltip(sample);
            UpdateTrayTemperature(sample);
        });
    }

    private void Device_AlarmTriggered(object? sender, AlarmEventArgs e)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            var settings = App.Current.Settings.Current;
            if (!settings.NotificationsEnabled)
                return;

            var title = string.IsNullOrWhiteSpace(settings.NotificationTitle)
                ? "ChillControl"
                : settings.NotificationTitle.Trim();

            var shown = App.Current.Notifications.Show($"{title} · {e.Title}", e.Message);
            if (!shown)
                _tray.ShowBalloon(title, e.Message, e.Critical);
        });
    }

    private void UpdateTrayTooltip(TelemetrySample? sample)
    {
        var settings = App.Current.Settings.Current;
        var cpu = App.Current.CpuTemperature.Celsius;

        var tip = "ChillControl\n";

        if (sample is { } latest && !double.IsNaN(latest.LiquidTempC))
        {
            tip += $"Liquid {latest.TempFor(settings.Fahrenheit):0.0}{settings.TemperatureUnit}" +
                   $" · Fan {latest.FanRpm:0} RPM · Pump {latest.PumpRpm:0} RPM";
        }
        else
        {
            tip += "Cooler not connected";
        }

        tip += cpu is { } c
            ? $"\nCPU {settings.DisplayTemperature(c):0.0}{settings.TemperatureUnit} ({App.Current.CpuTemperature.Source})"
            : "\nCPU temperature unavailable";

        _tray.UpdateTooltip(tip);
    }

    private void UpdateTrayTemperature(TelemetrySample? sample)
    {
        var settings = App.Current.Settings.Current;
        var source = settings.TrayTemperatureSource;

        if (string.Equals(source, "Off", StringComparison.OrdinalIgnoreCase))
        {
            _tray.ClearTemperatureIcon();
            return;
        }

        double? liquid = sample is { } latest && !double.IsNaN(latest.LiquidTempC)
            ? latest.LiquidTempC
            : null;
        double? cpu = App.Current.CpuTemperature.Celsius;

        var alternate = string.Equals(source, "Alternate", StringComparison.OrdinalIgnoreCase);
        var useCpu = string.Equals(source, "Cpu", StringComparison.OrdinalIgnoreCase);

        if (alternate)
        {
            if (Environment.TickCount64 - _lastTraySwap >= 5000)
            {
                _lastTraySwap = Environment.TickCount64;
                _trayShowCpu = !_trayShowCpu;
            }

            useCpu = _trayShowCpu;
            if (useCpu && cpu is null)
                useCpu = false;
            else if (!useCpu && liquid is null)
                useCpu = true;
        }

        var celsius = useCpu ? cpu : liquid;
        if (celsius is null)
        {
            // Never show a made-up CPU value: without Core Temp (or another real
            // CPU sensor) the tray keeps the normal application icon.
            _tray.ClearTemperatureIcon();
            return;
        }

        var display = settings.DisplayTemperature(celsius.Value);
        var text = Math.Round(display).ToString("0", CultureInfo.InvariantCulture);

        var warning = useCpu ? 75.0 : 45.0;
        var critical = useCpu ? 90.0 : 55.0;

        var color = celsius.Value >= critical
            ? System.Drawing.Color.FromArgb(255, 239, 68, 68)
            : celsius.Value >= warning
                ? System.Drawing.Color.FromArgb(255, 245, 158, 11)
                : useCpu
                    ? System.Drawing.Color.FromArgb(255, 20, 184, 166)
                    : System.Drawing.Color.FromArgb(255, 14, 165, 233);

        _tray.UpdateTemperatureIcon(text, color);
    }

    private void UpdateStatus(DeviceStatus status)
    {
        StatusText.Text = status.ShortText;

        var color = status switch
        {
            { DemoMode: true } => Color.FromArgb(255, 167, 139, 250),
            { Bootloader: true } => Color.FromArgb(255, 245, 158, 11),
            { Connected: true } => Color.FromArgb(255, 52, 211, 153),
            _ => Color.FromArgb(255, 148, 163, 184)
        };

        StatusDot.Fill = new SolidColorBrush(color);

        if (!status.Connected && !status.DemoMode && !string.IsNullOrWhiteSpace(status.Error))
            StatusText.Text = "Disconnected";

        if (status.Connected || status.DemoMode)
            StatusText.Text = status.ShortText;
    }

    public void ShowAboutPage() => Navigate("about");
}

internal static class NativeWindowHelpers
{
    public static void BringToFront(Window window)
    {
        try
        {
            var hwnd = WindowNative.GetWindowHandle(window);
            var foreground = Interop.NativeMethods.SetForegroundWindow(hwnd);
            if (!foreground)
            {
                Interop.NativeMethods.ShowWindow(hwnd, Interop.NativeMethods.SW_RESTORE);
                Interop.NativeMethods.SetForegroundWindow(hwnd);
            }
        }
        catch
        {
            // Focus is best effort.
        }
    }
}
