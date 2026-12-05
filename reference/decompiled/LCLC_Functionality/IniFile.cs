using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace LCLC_Functionality;

public class IniFile
{
	private string strFilename;

	public string FileName => strFilename;

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetPrivateProfileStringA", ExactSpelling = true, SetLastError = true)]
	private static extern int GetPrivateProfileString([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpApplicationName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpKeyName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDefault, StringBuilder lpReturnedString, int nSize, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "WritePrivateProfileStringA", ExactSpelling = true, SetLastError = true)]
	private static extern int WritePrivateProfileString([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpApplicationName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpKeyName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpString, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetPrivateProfileIntA", ExactSpelling = true, SetLastError = true)]
	private static extern int GetPrivateProfileInt([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpApplicationName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpKeyName, int nDefault, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "WritePrivateProfileStringA", ExactSpelling = true, SetLastError = true)]
	private static extern int FlushPrivateProfileString(int lpApplicationName, int lpKeyName, int lpString, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileName);

	public IniFile(string Filename)
	{
		strFilename = Filename;
	}

	public string GetString(string Section, string Key, string Default)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		int privateProfileString = GetPrivateProfileString(ref Section, ref Key, ref Default, stringBuilder, stringBuilder.Capacity, ref strFilename);
		if (privateProfileString > 0)
		{
			return Strings.Left(stringBuilder.ToString(), privateProfileString);
		}
		string result = default(string);
		return result;
	}

	public int GetInteger(string Section, string Key, int Default)
	{
		return GetPrivateProfileInt(ref Section, ref Key, Default, ref strFilename);
	}

	public bool GetBoolean(string Section, string Key, bool Default)
	{
		return GetPrivateProfileInt(ref Section, ref Key, 0 - (Default ? 1 : 0), ref strFilename) == 1;
	}

	public void WriteString(string Section, string Key, string Value)
	{
		WritePrivateProfileString(ref Section, ref Key, ref Value, ref strFilename);
		Flush();
	}

	public void WriteInteger(string Section, string Key, int Value)
	{
		WriteString(Section, Key, Conversions.ToString(Value));
		Flush();
	}

	public void WriteBoolean(string Section, string Key, bool Value)
	{
		WriteString(Section, Key, Conversions.ToString(0 - (Value ? 1 : 0)));
		Flush();
	}

	private void Flush()
	{
		FlushPrivateProfileString(0, 0, 0, ref strFilename);
	}
}
