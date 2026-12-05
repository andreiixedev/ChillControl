using System.Runtime.InteropServices;

namespace AntecChillControl.Interop;


/// Reads driver metadata straight from the PnP configuration manager. The
/// USBXpress <c>SI_GetDriverVersion</c> call only succeeds while a device
/// handle is open, so it's a fallback.
internal static class DeviceProperties
{
    // DEVPKEY_Device_DriverVersion / DEVPKEY_Device_DriverProvider.
    private static readonly Guid DevicePropertyGuid = new("a8b865dd-2e3d-4094-ad97-e593a70c75d6");
    private const uint DriverVersionPid = 3;
    private const uint DriverProviderPid = 9;

    private const uint DevPropTypeString = 0x12;
    private const int CrSuccess = 0;
    private const int CrBufferSmall = 26;

    private const string DeviceInstanceId = @"USB\VID_2433&PID_B111\CCV_1.0";

    [StructLayout(LayoutKind.Sequential)]
    private struct DevPropKey
    {
        public Guid FormatId;
        public uint PropertyId;
    }

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
    private static extern int CM_Locate_DevNodeW(out uint devInst, string deviceId, uint flags);

    [DllImport("cfgmgr32.dll")]
    private static extern int CM_Get_DevNode_PropertyW(
        uint devInst,
        ref DevPropKey propertyKey,
        out uint propertyType,
        IntPtr propertyBuffer,
        ref uint propertyBufferSize,
        uint flags);

    public static string? GetDriverVersion() => GetStringProperty(DriverVersionPid);

    public static string? GetDriverProvider() => GetStringProperty(DriverProviderPid);

    private static string? GetStringProperty(uint propertyId)
    {
        try
        {
            if (CM_Locate_DevNodeW(out var devInst, DeviceInstanceId, 0) != CrSuccess)
                return null;

            var key = new DevPropKey { FormatId = DevicePropertyGuid, PropertyId = propertyId };

            uint size = 0;
            var status = CM_Get_DevNode_PropertyW(
                devInst, ref key, out _, IntPtr.Zero, ref size, 0);

            if (status != CrBufferSmall || size == 0 || size > 4096)
                return null;

            var buffer = Marshal.AllocHGlobal((int)size);
            try
            {
                status = CM_Get_DevNode_PropertyW(
                    devInst, ref key, out var type, buffer, ref size, 0);

                if (status != CrSuccess || type != DevPropTypeString)
                    return null;

                return Marshal.PtrToStringUni(buffer);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        catch
        {
            return null;
        }
    }
}
