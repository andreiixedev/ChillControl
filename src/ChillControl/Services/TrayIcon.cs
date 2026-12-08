using System.Drawing;
using System.Runtime.InteropServices;
using AntecChillControl.Interop;

namespace AntecChillControl.Services;

/// It's works somehow
public sealed class TrayIcon : IDisposable
{
    private readonly IntPtr _hwnd;
    private readonly uint _callbackMessage = (uint)NativeMethods.WM_TRAYICON;
    private readonly uint _taskbarCreatedMessage;
    private readonly NativeMethods.SUBCLASSPROC _subclassProc;
    private readonly uint _id = 1;
    private readonly string _iconPath;
    private IntPtr _icon;
    private string _tooltip;
    private bool _added;
    private bool _temperatureIcon;
    private string _lastTemperatureText = string.Empty;
    private Color _lastTemperatureColor = Color.Empty;
    private bool _disposed;

    public TrayIcon(IntPtr hwnd, string tooltip, string iconPath)
    {
        _hwnd = hwnd;
        _tooltip = tooltip;
        _iconPath = iconPath;
        _subclassProc = WndProc;
        _taskbarCreatedMessage = NativeMethods.RegisterWindowMessageW("TaskbarCreated");
        _icon = NativeMethods.LoadImageW(
            IntPtr.Zero, iconPath, NativeMethods.IMAGE_ICON, 0, 0,
            NativeMethods.LR_LOADFROMFILE | NativeMethods.LR_DEFAULTSIZE);
        if (_icon == IntPtr.Zero)
            _icon = NativeMethods.LoadIconW(IntPtr.Zero, NativeMethods.IDI_APPLICATION);

        NativeMethods.SetWindowSubclass(_hwnd, _subclassProc, (UIntPtr)1, IntPtr.Zero);
        AddIcon();
    }

    public event EventHandler? OpenRequested;
    public event EventHandler? ExitRequested;
    public event EventHandler? MinimizeRequested;
    public event EventHandler? DeviceChanged;

    public bool MinimizeToTrayEnabled { get; set; } = true;

    public void UpdateTooltip(string tooltip)
    {
        _tooltip = tooltip;
        if (!_added)
            return;

        var data = CreateData(NativeMethods.NIF_TIP | NativeMethods.NIF_SHOWTIP);
        NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_MODIFY, ref data);
    }

    /// <summary>Replaces the tray icon with a drawn temperature badge.</summary>
    public void UpdateTemperatureIcon(string text, Color color)
    {
        if (!_added || _disposed)
            return;

        if (_temperatureIcon && text == _lastTemperatureText && color == _lastTemperatureColor)
            return;

        var size = NativeMethods.GetSystemMetrics(NativeMethods.SM_CXSMICON);
        if (size <= 0)
            size = 16;

        var icon = TemperatureIconFactory.Create(text, size, color);
        if (icon == IntPtr.Zero)
            return;

        var data = CreateData(NativeMethods.NIF_ICON | NativeMethods.NIF_TIP | NativeMethods.NIF_SHOWTIP);
        data.hIcon = icon;

        if (!NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_MODIFY, ref data))
        {
            NativeMethods.DestroyIcon(icon);
            return;
        }

        DestroyCurrentIcon();
        _icon = icon;
        _temperatureIcon = true;
        _lastTemperatureText = text;
        _lastTemperatureColor = color;
    }

    /// <summary>Restores the normal application icon in the notification area.</summary>
    public void ClearTemperatureIcon()
    {
        if (!_temperatureIcon || !_added || _disposed)
            return;

        var icon = NativeMethods.LoadImageW(
            IntPtr.Zero, _iconPath, NativeMethods.IMAGE_ICON, 0, 0,
            NativeMethods.LR_LOADFROMFILE | NativeMethods.LR_DEFAULTSIZE);
        if (icon == IntPtr.Zero)
            return;

        var data = CreateData(NativeMethods.NIF_ICON | NativeMethods.NIF_TIP | NativeMethods.NIF_SHOWTIP);
        data.hIcon = icon;

        if (!NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_MODIFY, ref data))
        {
            NativeMethods.DestroyIcon(icon);
            return;
        }

        DestroyCurrentIcon();
        _icon = icon;
        _temperatureIcon = false;
        _lastTemperatureText = string.Empty;
        _lastTemperatureColor = Color.Empty;
    }

    public void ShowBalloon(string title, string text, bool warning = false)
    {
        if (!_added)
            return;

        var data = CreateData(NativeMethods.NIF_INFO);
        data.szInfoTitle = Truncate(title, 63);
        data.szInfo = Truncate(text, 255);
        data.dwInfoFlags = warning ? NativeMethods.NIIF_WARNING : NativeMethods.NIIF_INFO;
        NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_MODIFY, ref data);
    }

    private void AddIcon()
    {
        if (_icon == IntPtr.Zero)
            return;

        var data = CreateData(
            NativeMethods.NIF_MESSAGE | NativeMethods.NIF_ICON | NativeMethods.NIF_TIP | NativeMethods.NIF_SHOWTIP);
        data.uCallbackMessage = _callbackMessage;
        _added = NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_ADD, ref data);
    }

    private NativeMethods.NOTIFYICONDATAW CreateData(uint flags)
    {
        return new NativeMethods.NOTIFYICONDATAW
        {
            cbSize = Marshal.SizeOf<NativeMethods.NOTIFYICONDATAW>(),
            hWnd = _hwnd,
            uID = _id,
            uFlags = flags,
            hIcon = _icon,
            szTip = Truncate(_tooltip, 127),
            szInfo = string.Empty,
            szInfoTitle = string.Empty
        };
    }

    private IntPtr WndProc(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam,
        UIntPtr uIdSubclass,
        IntPtr dwRefData)
    {
        if (msg == _taskbarCreatedMessage)
        {
            _added = false;
            AddIcon();
            return IntPtr.Zero;
        }

        if (msg == _callbackMessage)
        {
            var mouseMessage = (int)(lParam.ToInt64() & 0xFFFF);
            if (mouseMessage == NativeMethods.WM_LBUTTONDBLCLK)
                OpenRequested?.Invoke(this, EventArgs.Empty);
            else if (mouseMessage == NativeMethods.WM_RBUTTONUP)
                ShowContextMenu();
            return IntPtr.Zero;
        }

        if (msg == NativeMethods.WM_COMMAND)
        {
            var command = (int)(wParam.ToInt64() & 0xFFFF);
            if (command == 1)
                OpenRequested?.Invoke(this, EventArgs.Empty);
            else if (command == 2)
                ExitRequested?.Invoke(this, EventArgs.Empty);
            return IntPtr.Zero;
        }

        if (msg == NativeMethods.WM_SYSCOMMAND)
        {
            var command = (int)(wParam.ToInt64() & 0xFFF0);
            if (command == NativeMethods.SC_MINIMIZE && MinimizeToTrayEnabled)
            {
                MinimizeRequested?.Invoke(this, EventArgs.Empty);
                return IntPtr.Zero;
            }
        }

        if (msg == NativeMethods.WM_DEVICECHANGE)
        {
            DeviceChanged?.Invoke(this, EventArgs.Empty);
        }

        return NativeMethods.DefSubclassProc(hWnd, msg, wParam, lParam);
    }

    private void ShowContextMenu()
    {
        var menu = NativeMethods.CreatePopupMenu();
        if (menu == IntPtr.Zero)
            return;

        try
        {
            NativeMethods.AppendMenuW(menu, NativeMethods.MF_STRING, (UIntPtr)1, "Open ChillControl");
            NativeMethods.AppendMenuW(menu, NativeMethods.MF_SEPARATOR, UIntPtr.Zero, null);
            NativeMethods.AppendMenuW(menu, NativeMethods.MF_STRING, (UIntPtr)2, "Exit");

            NativeMethods.GetCursorPos(out var point);
            NativeMethods.SetForegroundWindow(_hwnd);
            var command = NativeMethods.TrackPopupMenu(
                menu,
                NativeMethods.TPM_RETURNCMD | NativeMethods.TPM_RIGHTBUTTON,
                point.X, point.Y, 0, _hwnd, IntPtr.Zero);

            NativeMethods.PostMessageW(_hwnd, NativeMethods.WM_NULL, IntPtr.Zero, IntPtr.Zero);

            if (command == 1)
                OpenRequested?.Invoke(this, EventArgs.Empty);
            else if (command == 2)
                ExitRequested?.Invoke(this, EventArgs.Empty);
        }
        finally
        {
            NativeMethods.DestroyMenu(menu);
        }
    }

    private static string Truncate(string value, int max)
        => value.Length <= max ? value : value[..max];

    private void DestroyCurrentIcon()
    {
        if (_icon == IntPtr.Zero)
            return;

        NativeMethods.DestroyIcon(_icon);
        _icon = IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        if (_added)
        {
            var data = CreateData(0);
            NativeMethods.Shell_NotifyIconW(NativeMethods.NIM_DELETE, ref data);
            _added = false;
        }

        NativeMethods.RemoveWindowSubclass(_hwnd, _subclassProc, (UIntPtr)1);
        DestroyCurrentIcon();
    }
}
