namespace AntecChillControl.Models;

/// User settings save as JSON under %LOCALAPPDATA%\ChillControl? Yea lol
public sealed class AppSettings
{
    public int SchemaVersion { get; set; } = 3;

    // Mode: 0 = Custom, 1 = Silent, 2 = Extreme (same values as the shitty device protocol).
    public int RunningMode { get; set; } = 0;

    public bool Fahrenheit { get; set; }
    public string TrayTemperatureSource { get; set; } = "Cpu";
    public bool NotificationsEnabled { get; set; } = true;
    public string NotificationTitle { get; set; } = "ChillControl";
    public bool RunOnStartup { get; set; }
    public bool StartMinimized { get; set; }
    public bool MinimizeToTray { get; set; } = true;
    public bool CloseToTray { get; set; } = true;
    public bool DemoMode { get; set; }
    public string Theme { get; set; } = "Default";

    // Logging / statistics
    public bool EnableLog { get; set; }
    public int LogIntervalSeconds { get; set; } = 1;
    public int StatisticsMinutes { get; set; } = 1;

    // Pump LED
    public bool LedEnabled { get; set; }
    public int LedR { get; set; } = 25;
    public int LedG { get; set; } = 25;
    public int LedB { get; set; } = 255;

    // Fan / pump alarms (RPM)
    public bool Fan1AlarmEnabled { get; set; }
    public int Fan1AlarmThreshold { get; set; } = 200;
    public int Fan1AlarmTolerance { get; set; } = 50;

    public bool Fan2AlarmEnabled { get; set; }
    public int Fan2AlarmThreshold { get; set; } = 200;
    public int Fan2AlarmTolerance { get; set; } = 50;

    // Liquid temperature alarm (Celsius)
    public bool Temp1AlarmEnabled { get; set; }
    public int Temp1AlarmThreshold { get; set; } = 60;
    public int Temp1AlarmTolerance { get; set; } = 5;
    public bool Temp1ShowInTray { get; set; } = true;

    // Custom-mode pump/fan regulation (Celsius).
    public int SetpointCelsius { get; set; } = 40;
    public int SensorInputCelsius { get; set; } = 50;

    public double DisplayTemperature(double celsius)
        => Fahrenheit ? celsius * 9.0 / 5.0 + 32.0 : celsius;

    public double ToCelsius(double displayed)
        => Fahrenheit ? (displayed - 32.0) * 5.0 / 9.0 : displayed;

    public string TemperatureUnit => Fahrenheit ? "°F" : "°C";

    public AppSettings Clone()
    {
        return (AppSettings)MemberwiseClone();
    }
}
