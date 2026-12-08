using System.Threading;
using AntecChillControl.Controls;
using AntecChillControl.Interop;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;

namespace AntecChillControl;

public partial class App : Application
{
    private static Mutex? _singleInstanceMutex;

    public static new App Current => (App)Application.Current;

    public SettingsService Settings { get; private set; } = null!;
    public TelemetryHub Telemetry { get; private set; } = null!;
    public DeviceService Device { get; private set; } = null!;
    public LogService Log { get; private set; } = null!;
    public SystemInfoService SystemInfo { get; private set; } = null!;
    public CpuTemperatureService CpuTemperature { get; private set; } = null!;
    public NotificationService Notifications { get; private set; } = null!;
    public MainWindow? MainWindow { get; private set; }

    public App()
    {
        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _singleInstanceMutex = new Mutex(true, @"Local\ChillControl.SingleInstance", out var createdNew);
        if (!createdNew)
        {
            NativeMethods.MessageBox(IntPtr.Zero,
                "ChillControl is already running.\nLook for it in the notification area.",
                "ChillControl", 0x40);
            Environment.Exit(0);
            return;
        }

        var commandLine = Environment.GetCommandLineArgs();
        var demo = commandLine.Any(a =>
            a.Equals("--demo", StringComparison.OrdinalIgnoreCase) ||
            a.Equals("-debug", StringComparison.OrdinalIgnoreCase));
        var minimized = commandLine.Any(a =>
            a.Equals("--minimized", StringComparison.OrdinalIgnoreCase) ||
            a.Equals("-minimized", StringComparison.OrdinalIgnoreCase));

        Settings = new SettingsService();
        if (demo && !Settings.Current.DemoMode)
        {
            Settings.Current.DemoMode = true;
            Settings.Save();
        }

        var runOnStartup = Settings.Current.RunOnStartup;
        _ = Task.Run(() => StartupService.Sync(runOnStartup));

        Telemetry = new TelemetryHub();
        Log = new LogService(Settings);
        Device = new DeviceService(Settings, Telemetry, Log);
        SystemInfo = new SystemInfoService();
        CpuTemperature = new CpuTemperatureService(Settings);
        Notifications = new NotificationService(Log);
        Notifications.Initialize();

        MainWindow = new MainWindow(minimized);
        MainWindow.Activate();
        ApplyTheme();

        Notifications.Activated += (_, _) =>
            MainWindow?.DispatcherQueue.TryEnqueue(() => MainWindow?.ShowFromTray());

        CpuTemperature.Start();
        Device.Start();

        if (minimized || (Settings.Current.StartMinimized && Settings.Current.MinimizeToTray))
            MainWindow.HideToTray();
        else
            _ = CheckForUpdatesOnStartupAsync();
    }

    private async Task CheckForUpdatesOnStartupAsync()
    {
        try
        {
            // Give the window time to finish loading before showing a dialog.
            await Task.Delay(TimeSpan.FromSeconds(4));

#if DEBUG
            if (Environment.GetEnvironmentVariable("CHILLCONTROL_FAKE_UPDATE") == "1")
            {
                var fake = new UpdateInfo
                {
                    Version = new Version(2, 0, 1, 0),
                    TagName = "v2.0.1",
                    Name = "ChillControl 2.0.1",
                    Body = "Test release notes:\n- Fixed the °F gauge scale.\n- The LED now turns off when disabled.\n- Added the GitHub profile and update checks.",
                    HtmlUrl = UpdateService.ReleasesPageUrl,
                    PublishedAt = DateTimeOffset.Now
                };
                var fakeRoot = MainWindow?.Content?.XamlRoot;
                if (fakeRoot is not null)
                    await UpdateDialog.ShowAsync(fakeRoot, fake, typeof(App).Assembly.GetName().Version ?? new Version(2, 0, 0, 0));
                return;
            }
#endif

            var current = typeof(App).Assembly.GetName().Version ?? new Version(2, 0, 0, 0);
            var result = await UpdateService.CheckAsync(current);
            if (result.Status != UpdateCheckStatus.UpdateAvailable || result.Update is not { } update)
                return;

            var xamlRoot = MainWindow?.Content?.XamlRoot;
            if (xamlRoot is null)
                return;

            await UpdateDialog.ShowAsync(xamlRoot, update, current);
        }
        catch
        {
            // An update check must never affect startup.
        }
    }

    public void ApplyTheme()
    {
        if (MainWindow?.Content is FrameworkElement root && Settings is not null)
        {
            root.RequestedTheme = Settings.Current.Theme switch
            {
                "Light" => ElementTheme.Light,
                "Dark" => ElementTheme.Dark,
                _ => ElementTheme.Default
            };
        }
    }

    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        try
        {
            Log?.Error("Unhandled exception: " + e.Exception);
        }
        catch
        {
            // Ignore.
        }

        NativeMethods.MessageBox(IntPtr.Zero,
            "An unexpected error occurred:\n\n" + e.Exception.Message,
            "ChillControl", 0x10);
    }
}
