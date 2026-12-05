namespace AntecChillControl.Models;

public sealed record DeviceStatus(
    bool Connected,
    bool DemoMode,
    bool Bootloader,
    string? DeviceName,
    string? Error)
{
    public static DeviceStatus Disconnected(string? error = null)
        => new(false, false, false, null, error);

    public string ShortText
    {
        get
        {
            if (DemoMode) return "Demo mode";
            if (Bootloader) return "Bootloader mode";
            return Connected ? "Connected" : "Disconnected";
        }
    }
}
