using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LCLC_Functionality;

[StandardModule]
internal sealed class USB
{
	public const int SI_RETURN_SERIAL_NUMBER = 0;

	public const int SI_RETURN_DESCRIPTION = 1;

	public const int SI_RETURN_LINK_NAME = 2;

	public const int SI_RETURN_VID = 3;

	public const int SI_RETURN_PID = 4;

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

	public const int SI_QUEUE_NO_OVERRUN = 0;

	public const int SI_QUEUE_OVERRUN = 1;

	public const int SI_QUEUE_READY = 2;

	public const int SI_MAX_DEVICE_STRLEN = 256;

	public const int SI_MAX_READ_SIZE = 64;

	public const int SI_MAX_WRITE_SIZE = 64;

	public const int INVALID_HANDLE_VALUE = 1;

	public const int MAX_PACKET_SIZE = 64;

	public const int MAX_WRITE_PKTS = 8;

	public const int FT_READ_MSG = 0;

	public const int FT_WRITE_MSG = 1;

	public const int FT_READ_ACK = 2;

	public const int FT_MSG_SIZE = 3;

	public const int WM_DEVICECHANGE = 537;

	public const int DBT_DEVICEARRIVAL = 32768;

	public const int DBT_DEVNODES_CHANGED = 7;

	public static uint hUSBDevice;

	public static int Status;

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
	public static extern int SI_GetTimeouts(ref int lpdwReadTimeout, ref int lpdwWriteTimeout);

	[DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int SI_CheckRXQueue(uint cyHandle, ref uint lpdwNumBytesInQueue, ref uint lpdwQueueStatus);

	[DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int SI_GetDLLVersion(ref int highByte, ref int lowByte);

	[DllImport("SiUSBXp.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	public static extern int SI_GetDriverVersion(ref int highByte, ref int lowByte);

	public static object ConvertToVBString(object Str)
	{
		string text = "";
		int num = 0;
		while (Conversions.ToBoolean(Operators.AndObject(num < 256, Operators.CompareObjectNotEqual(NewLateBinding.LateIndexGet(Str, new object[1] { num }, null), 0, TextCompare: false))))
		{
			text += Conversions.ToString(Strings.Chr(Conversions.ToInteger(NewLateBinding.LateIndexGet(Str, new object[1] { num }, null))));
			num = checked(num + 1);
		}
		return text;
	}
}
