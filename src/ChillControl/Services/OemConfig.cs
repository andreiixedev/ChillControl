using AntecChillControl.Interop;

namespace AntecChillControl.Services;

/// Nothing special
public sealed class OemConfig
{
    public int Oem { get; }
    public int LedR { get; }
    public int LedG { get; }
    public int LedB { get; }

    private OemConfig(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            Oem = 0;
            LedR = 25;
            LedG = 25;
            LedB = 255;
            return;
        }

        Oem = ReadInt(path, "OEM", "OEM", 0);
        LedR = ReadInt(path, "LEDSettings", "LEDRed", 25);
        LedG = ReadInt(path, "LEDSettings", "LEDGreen", 25);
        LedB = ReadInt(path, "LEDSettings", "LEDBlue", 255);
    }

    public static OemConfig Load(string baseDirectory)
        => new(Path.Combine(baseDirectory, "CCIVSettings.ini"));

    private static int ReadInt(string path, string section, string key, int fallback)
    {
        try
        {
            var value = NativeMethods.GetPrivateProfileIntW(section, key, fallback, path);
            return unchecked((int)value);
        }
        catch
        {
            return fallback;
        }
    }
}
