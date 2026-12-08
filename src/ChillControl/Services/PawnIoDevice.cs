using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace AntecChillControl.Services;

/// <summary>
/// Minimal client for the signed PawnIO kernel driver.
///
/// PawnIO exposes a small scriptable kernel module interface. A module
/// (<c>IntelMSR.bin</c>) is loaded once per handle, after which named functions
/// can be invoked with arrays of 64-bit values. This is the same protocol used
/// by LibreHardwareMonitor; the driver itself is a separate, signed component
/// and is installed by the ChillControl installer.
///
/// The device object requires administrator rights, so the application runs
/// elevated (see app.manifest).
/// </summary>
internal sealed class PawnIoDevice : IDisposable
{
    private const uint DeviceType = 41394u << 16; // 0xA1B20000
    private const uint FunctionLoadBinary = 0x821;
    private const uint FunctionExecute = 0x841;
    private const uint IoctlLoadBinary = DeviceType | (FunctionLoadBinary << 2);
    private const uint IoctlExecute = DeviceType | (FunctionExecute << 2);
    private const int FunctionNameLength = 32;
    private const string DevicePath = @"\\?\GLOBALROOT\Device\PawnIO";

    private readonly SafeFileHandle _handle;

    private PawnIoDevice(SafeFileHandle handle) => _handle = handle;

    public bool IsOpen => !_handle.IsInvalid && !_handle.IsClosed;

    /// <summary>True when the PawnIO setup registered itself on this machine.</summary>
    public static bool IsInstalled => InstalledVersion is not null;

    public static Version? InstalledVersion
    {
        get
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO");
                if (Version.TryParse(key?.GetValue("DisplayVersion") as string, out var version))
                    return version;

                using var baseKey = RegistryKey.OpenBaseKey(
                    RegistryHive.LocalMachine,
                    RegistryView.Registry64);
                using var key64 = baseKey.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO");
                return Version.TryParse(key64?.GetValue("DisplayVersion") as string, out version)
                    ? version
                    : null;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Opens the PawnIO device and loads the supplied module binary into it.
    /// Returns null and a human-readable reason when the driver is missing,
    /// not running, or the process is not elevated.
    /// </summary>
    public static PawnIoDevice? TryLoad(byte[] module, out string error)
    {
        error = string.Empty;

        if (!IsInstalled)
        {
            error = "PawnIO sensor driver is not installed.";
            return null;
        }

        SafeFileHandle handle = CreateFileW(
            DevicePath,
            FileAccessReadWrite,
            FileShareReadWrite,
            IntPtr.Zero,
            OpenExisting,
            FileAttributeNormal,
            IntPtr.Zero);

        if (handle.IsInvalid)
        {
            var code = Marshal.GetLastWin32Error();
            handle.Dispose();
            error = code == 5
                ? "PawnIO driver access denied. ChillControl must run as administrator."
                : $"PawnIO driver could not be opened (Win32 error {code}).";
            return null;
        }

        var pinned = GCHandle.Alloc(module, GCHandleType.Pinned);
        try
        {
            var ok = DeviceIoControl(
                handle,
                IoctlLoadBinary,
                pinned.AddrOfPinnedObject(),
                (uint)module.Length,
                IntPtr.Zero,
                0,
                out _,
                IntPtr.Zero);

            if (!ok)
            {
                var code = Marshal.GetLastWin32Error();
                handle.Dispose();
                error = $"PawnIO sensor module could not be loaded (Win32 error {code}).";
                return null;
            }
        }
        catch
        {
            handle.Dispose();
            throw;
        }
        finally
        {
            pinned.Free();
        }

        return new PawnIoDevice(handle);
    }

    /// <summary>
    /// Executes a module function. Input and output are arrays of 64-bit
    /// values; the function name is a fixed 32-byte ASCII field.
    /// </summary>
    public long[] Execute(string function, long[] input, int outputLength)
    {
        if (!IsOpen || outputLength <= 0)
            return Array.Empty<long>();

        var name = new byte[FunctionNameLength];
        var nameBytes = Encoding.ASCII.GetBytes(function);
        Buffer.BlockCopy(nameBytes, 0, name, 0, Math.Min(FunctionNameLength - 1, nameBytes.Length));

        var inputBytes = new byte[FunctionNameLength + (input.Length * sizeof(long))];
        Buffer.BlockCopy(name, 0, inputBytes, 0, FunctionNameLength);
        Buffer.BlockCopy(input, 0, inputBytes, FunctionNameLength, input.Length * sizeof(long));

        var outputBytes = new byte[outputLength * sizeof(long)];

        var inputPin = GCHandle.Alloc(inputBytes, GCHandleType.Pinned);
        var outputPin = GCHandle.Alloc(outputBytes, GCHandleType.Pinned);
        try
        {
            var ok = DeviceIoControl(
                _handle,
                IoctlExecute,
                inputPin.AddrOfPinnedObject(),
                (uint)inputBytes.Length,
                outputPin.AddrOfPinnedObject(),
                (uint)outputBytes.Length,
                out var returned,
                IntPtr.Zero);

            if (!ok || returned < sizeof(long))
                return Array.Empty<long>();

            var count = (int)(returned / sizeof(long));
            var result = new long[count];
            Buffer.BlockCopy(outputBytes, 0, result, 0, count * sizeof(long));
            return result;
        }
        finally
        {
            inputPin.Free();
            outputPin.Free();
        }
    }

    public void Dispose() => _handle.Dispose();

    private const uint FileAccessReadWrite = 0xC0000000;
    private const uint FileShareReadWrite = 0x00000003;
    private const uint OpenExisting = 3;
    private const uint FileAttributeNormal = 0x00000080;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFileW(
        string fileName,
        uint desiredAccess,
        uint shareMode,
        IntPtr securityAttributes,
        uint creationDisposition,
        uint flagsAndAttributes,
        IntPtr templateFile);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DeviceIoControl(
        SafeFileHandle device,
        uint ioControlCode,
        IntPtr inBuffer,
        uint inBufferSize,
        IntPtr outBuffer,
        uint outBufferSize,
        out uint bytesReturned,
        IntPtr overlapped);
}
