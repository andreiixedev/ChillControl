using System.Text.Json;
using AntecChillControl.Models;

namespace AntecChillControl.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public string SettingsDirectory { get; }
    public string SettingsPath { get; }
    public AppSettings Current { get; private set; }

    public event EventHandler? Changed;

    public SettingsService()
    {
        SettingsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ChillControl");
        Directory.CreateDirectory(SettingsDirectory);
        SettingsPath = Path.Combine(SettingsDirectory, "settings.json");
        Current = Load();
    }

    private AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (loaded is not null)
                    return Normalize(loaded);
            }
        }
        catch
        {
            // Corrupt settings should never stop the application.
        }

        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(Current, JsonOptions));
        }
        catch
        {
            // Persisting settings is best effort.
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Update(Action<AppSettings> mutate)
    {
        mutate(Current);
        Save();
    }

    public void ResetToDefaults()
    {
        Current = new AppSettings();
        Save();
    }

    private static AppSettings Normalize(AppSettings s)
    {
        s.RunningMode = Math.Clamp(s.RunningMode, 0, 2);
        s.LogIntervalSeconds = Math.Clamp(s.LogIntervalSeconds, 1, 3600);
        s.StatisticsMinutes = Math.Clamp(s.StatisticsMinutes, 1, 120);

        s.LedR = Math.Clamp(s.LedR, 0, 255);
        s.LedG = Math.Clamp(s.LedG, 0, 255);
        s.LedB = Math.Clamp(s.LedB, 0, 255);

        s.SetpointCelsius = Math.Clamp(s.SetpointCelsius, 20, 60);
        s.SensorInputCelsius = Math.Clamp(s.SensorInputCelsius, 5, 70);

        s.Fan1AlarmThreshold = Math.Clamp(s.Fan1AlarmThreshold, 0, 6000);
        s.Fan1AlarmTolerance = Math.Clamp(s.Fan1AlarmTolerance, 0, 6000);
        s.Fan2AlarmThreshold = Math.Clamp(s.Fan2AlarmThreshold, 0, 6000);
        s.Fan2AlarmTolerance = Math.Clamp(s.Fan2AlarmTolerance, 0, 6000);

        s.Temp1AlarmThreshold = Math.Clamp(s.Temp1AlarmThreshold, 20, 70);
        s.Temp1AlarmTolerance = Math.Clamp(s.Temp1AlarmTolerance, 0, 20);

        if (s.Theme is not ("Default" or "Light" or "Dark")) s.Theme = "Default";

        if (s.TrayTemperatureSource is not ("Cpu" or "Liquid" or "Alternate" or "Off"))
            s.TrayTemperatureSource = "Cpu";

        s.NotificationTitle = (s.NotificationTitle ?? string.Empty).Trim();
        if (s.NotificationTitle.Length == 0)
            s.NotificationTitle = "ChillControl";
        if (s.NotificationTitle.Length > 60)
            s.NotificationTitle = s.NotificationTitle[..60];

        return s;
    }
}
