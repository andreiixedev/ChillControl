using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace AntecChillControl.Services;

/// <summary>
/// Shows real Windows toast notifications through the Windows App SDK. When the
/// platform refuses to register (for example a machine with notifications
/// disabled) the caller falls back to the tray balloon.
/// </summary>
public sealed class NotificationService : IDisposable
{
    private readonly LogService? _log;
    private bool _registered;
    private bool _disposed;

    public NotificationService(LogService? log = null)
    {
        _log = log;
    }

    /// <summary>Raised when the user clicks a notification.</summary>
    public event EventHandler? Activated;

    public bool IsAvailable => _registered;

    public void Initialize()
    {
        if (_registered)
            return;

        try
        {
            AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
            AppNotificationManager.Default.Register();
            _registered = true;
        }
        catch (Exception ex)
        {
            _registered = false;
            _log?.Error("App notifications: " + ex.Message);
        }
    }

    public bool Show(string title, string message)
    {
        if (!_registered)
            return false;

        try
        {
            var notification = new AppNotificationBuilder()
                .AddText(title)
                .AddText(message)
                .BuildNotification();

            notification.Tag = "chillcontrol-alarm";
            notification.Group = "alarms";
            AppNotificationManager.Default.Show(notification);
            return true;
        }
        catch (Exception ex)
        {
            _log?.Error("Show notification: " + ex.Message);
            return false;
        }
    }

    private void OnNotificationInvoked(
        AppNotificationManager sender,
        AppNotificationActivatedEventArgs args)
    {
        Activated?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        try
        {
            if (_registered)
            {
                AppNotificationManager.Default.NotificationInvoked -= OnNotificationInvoked;
                AppNotificationManager.Default.Unregister();
            }
        }
        catch
        {
            // Shutdown is best effort.
        }

        _registered = false;
    }
}
