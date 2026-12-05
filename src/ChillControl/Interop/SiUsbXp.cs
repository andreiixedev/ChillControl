using System.Runtime.InteropServices;

namespace AntecChillControl.Interop;

/// The DLL is 32-bit, Why fukking not exist 64x. Aia E stick on 86x
internal static class SiUsbXp
{
    public const string DeviceName = "ccv_1.0";
    public const string BootloaderSuffix = "~";

    public const int SI_SUCCESS = 0;
    public const int SI_DEVICE_NOT_FOUND = 255;
    public const int SI_INVALID_HANDLE = 1;
    public const int SI_READ_ERROR = 2;
    public const int SI_RX_QUEUE_NOT_READY = 3;
    public const int SI_WRITE_ERROR = 4;
    public const int SI_RESET_ERROR = 5;
    public const int SI_INVALID_BUFFER = 6;
    public const int SI_INVALID_REQUEST_LENGTH = 7;
    public const int SI_DEVICE_IO_FAILED = 8;

    public const int SI_MAX_DEVICE_STRLEN = 256;
    public const int PacketSize = 32;

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_GetNumDevices(ref int lpwdNumDevices);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_GetProductString(int dwDeviceNum, ref byte lpvDeviceString, int dwFlags);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_Open(uint dwDevice, ref uint cyHandle);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_Close(uint cyHandle);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_Read(uint cyHandle, ref byte lpBuffer, int dwBytesToRead, ref int lpdwBytesReturned, int lpOverlapped);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_Write(uint cyHandle, ref byte lpBuffer, int dwBytesToWrite, ref int lpdwBytesWritten, int lpOverlapped);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_SetTimeouts(int dwReadTimeout, int dwWriteTimeout);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_GetDLLVersion(ref int highByte, ref int lowByte);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_GetDriverVersion(ref int highByte, ref int lowByte);

    [DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
    public static extern int SI_CheckRXQueue(uint cyHandle, ref uint lpdwNumBytesInQueue, ref uint lpdwQueueStatus);

    public static string? ReadProductString(int deviceIndex)
    {
        var buffer = new byte[SI_MAX_DEVICE_STRLEN + 1];
        var status = SI_GetProductString(deviceIndex, ref buffer[0], 0);
        if (status != SI_SUCCESS)
            return null;

        var length = Array.IndexOf(buffer, (byte)0);
        if (length < 0)
            length = buffer.Length;
        return System.Text.Encoding.ASCII.GetString(buffer, 0, length);
    }

    public static string StatusText(int status) => status switch
    {
        SI_SUCCESS => "Success",
        SI_DEVICE_NOT_FOUND => "Device not found",
        SI_INVALID_HANDLE => "Invalid handle",
        SI_READ_ERROR => "Read error",
        SI_RX_QUEUE_NOT_READY => "RX queue not ready",
        SI_WRITE_ERROR => "Write error",
        SI_RESET_ERROR => "Reset error",
        SI_INVALID_BUFFER => "Invalid buffer",
        SI_INVALID_REQUEST_LENGTH => "Invalid request length",
        SI_DEVICE_IO_FAILED => "Device I/O failed",
        _ => $"USBXpress error {status}"
    };
}
