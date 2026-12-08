using System.Runtime.InteropServices;
using AntecChillControl.Controls;
using AntecChillControl.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AntecChillControl.Pages;

public sealed partial class AboutPage : Page
{
    private bool _checkingUpdates;

    public AboutPage()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    private static Version CurrentVersion =>
        typeof(AboutPage).Assembly.GetName().Version ?? new Version(2, 1, 0, 0);

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var version = CurrentVersion;
        VersionText.Text = $"Version {UpdateDialog.Format(version)}";
        AppVersionValue.Text = version.ToString();

        DllValue.Text = DeviceService.GetDllVersion();
        DriverValue.Text = FormatDriver();
        RuntimeValue.Text = RuntimeInformation.FrameworkDescription;

        try
        {
            OsValue.Text = $"{Environment.OSVersion.VersionString} (build {Environment.OSVersion.Version.Build})";
        }
        catch
        {
            OsValue.Text = "—";
        }

        ArchValue.Text = $"{RuntimeInformation.ProcessArchitecture} process on {RuntimeInformation.OSArchitecture} Windows";
    }

    private static string FormatDriver()
    {
        var version = DeviceService.GetDriverVersion();
        var provider = DeviceService.GetDriverProvider();
        return string.IsNullOrWhiteSpace(provider) ? version : $"{version} ({provider})";
    }

    private void SetUpdateStatus(string text)
    {
        UpdateStatusText.Text = text;
        UpdateStatusText.Visibility = string.IsNullOrEmpty(text)
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private async void CheckUpdates_Click(object sender, RoutedEventArgs e)
    {
        if (_checkingUpdates)
            return;

        _checkingUpdates = true;
        CheckUpdatesButton.IsEnabled = false;
        SetUpdateStatus("Checking GitHub releases…");

        try
        {
            var current = CurrentVersion;
            var result = await UpdateService.CheckAsync(current);

            switch (result.Status)
            {
                case UpdateCheckStatus.UpdateAvailable when result.Update is { } update:
                    SetUpdateStatus($"Update available: {UpdateDialog.Format(update.Version)}");
                    await UpdateDialog.ShowAsync(XamlRoot, update, current);
                    break;

                case UpdateCheckStatus.UpToDate:
                    SetUpdateStatus($"You're up to date ({UpdateDialog.Format(current)}).");
                    break;

                case UpdateCheckStatus.NoReleases:
                    SetUpdateStatus("No releases published on GitHub yet.");
                    break;

                default:
                    SetUpdateStatus("Could not check for updates. Try again later.");
                    break;
            }
        }
        catch (Exception ex)
        {
            SetUpdateStatus("Could not check for updates: " + ex.Message);
        }
        finally
        {
            CheckUpdatesButton.IsEnabled = true;
            _checkingUpdates = false;
        }
    }
}
