using AntecChillControl.Models;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Pages;

public sealed partial class FirmwarePage : Page
{
    public FirmwarePage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private App App => (App)Application.Current;

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        App.Device.StatusChanged += Device_StatusChanged;

        DllValue.Text = DeviceService.GetDllVersion();
        DriverValue.Text = DeviceService.GetDriverVersion();

        UpdateStatus(App.Device.Status);
        UpdateFiles();
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        App.Device.StatusChanged -= Device_StatusChanged;
    }

    private void Device_StatusChanged(object? sender, DeviceStatus status)
    {
        DispatcherQueue.TryEnqueue(() => UpdateStatus(status));
    }

    private void UpdateStatus(DeviceStatus status)
    {
        StatusValue.Text = status.ShortText;
        NameValue.Text = status.DeviceName ?? "—";

        if (status.Bootloader)
        {
            LaunchBootloaderButton.IsEnabled = true;
            EnterBootloaderButton.IsEnabled = false;
            MessageText.Text = "Cooler is in bootloader mode. Launch USBBootloader to continue.";
        }
        else
        {
            LaunchBootloaderButton.IsEnabled = File.Exists(DeviceService.BootloaderPath) &&
                                               status.Connected;
            EnterBootloaderButton.IsEnabled = status.Connected;
        }

        if (!status.Connected && !status.Bootloader && !status.DemoMode)
            MessageText.Text = status.Error ?? "Connect the cooler to update its firmware.";
    }

    private void UpdateFiles()
    {
        var bootloader = DeviceService.BootloaderPath;
        var firmwareDir = Path.Combine(AppContext.BaseDirectory, "Firmware");
        var driverDir = Path.Combine(AppContext.BaseDirectory, "Driver");

        var lines = new List<string>
        {
            $"USBBootloader.exe: {(File.Exists(bootloader) ? "present" : "missing")}"
        };

        if (Directory.Exists(firmwareDir))
        {
            var files = Directory.GetFiles(firmwareDir);
            lines.Add(files.Length == 0
                ? "Firmware folder: empty"
                : "Firmware: " + string.Join(", ", files.Select(Path.GetFileName)));
        }
        else
        {
            lines.Add("Firmware folder: missing");
        }

        lines.Add(Directory.Exists(driverDir)
            ? "Driver folder: present"
            : "Driver folder: missing");

        FilesText.Text = string.Join(Environment.NewLine, lines);
    }

    private async void EnterBootloaderButton_Click(object sender, RoutedEventArgs e)
    {
        EnterBootloaderButton.IsEnabled = false;
        MessageText.Text = "Requesting bootloader mode…";

        var ok = await App.Device.EnterBootloaderAsync(TimeSpan.FromSeconds(6));

        if (ok)
        {
            MessageText.Text = "Bootloader requested. Launch USBBootloader to continue.";
            LaunchBootloaderButton.IsEnabled = File.Exists(DeviceService.BootloaderPath);
        }
        else
        {
            MessageText.Text = "The cooler did not acknowledge the request. Check the connection and try again.";
            EnterBootloaderButton.IsEnabled = App.Device.Status.Connected;
        }
    }

    private void LaunchBootloaderButton_Click(object sender, RoutedEventArgs e)
    {
        if (DeviceService.LaunchBootloader())
            MessageText.Text = "USBBootloader launched. Follow its instructions.";
        else
            MessageText.Text = "USBBootloader.exe could not be started. Check that it is next to the application.";
    }
}
