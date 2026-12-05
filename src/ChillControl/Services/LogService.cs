using System.Text;
using AntecChillControl.Models;

namespace AntecChillControl.Services;

/// CSV-style telemetry log compatible in spirit with the original log.
public sealed class LogService
{
    private readonly SettingsService _settings;
    private readonly object _gate = new();
    private DateTime _lastEntry = DateTime.MinValue;

    public string LogDirectory { get; }

    public LogService(SettingsService settings)
    {
        _settings = settings;
        LogDirectory = Path.Combine(settings.SettingsDirectory, "logs");
        Directory.CreateDirectory(LogDirectory);
    }

    public void MaybeLog(TelemetrySample sample)
    {
        var s = _settings.Current;
        if (!s.EnableLog)
            return;

        lock (_gate)
        {
            if ((sample.Timestamp - _lastEntry).TotalSeconds < Math.Max(1, s.LogIntervalSeconds))
                return;
            _lastEntry = sample.Timestamp;
        }

        try
        {
            var path = Path.Combine(LogDirectory, $"chillcontrol-{sample.Timestamp:yyyyMMdd}.log");
            var isNew = !File.Exists(path);
            using var writer = new StreamWriter(path, append: true, Encoding.UTF8);
            if (isNew)
            {
                writer.WriteLine("Timestamp\tLiquidTempC\tNoiseDb\tFanRpm\tPumpRpm\tMode");
            }

            writer.WriteLine(
                $"{sample.Timestamp:yyyy-MM-dd HH:mm:ss}\t{sample.LiquidTempC:0.0}\t{sample.NoiseDb:0.0}\t{sample.FanRpm:0}\t{sample.PumpRpm:0}\t{ModeNames.Name(s.RunningMode)}");
        }
        catch
        {
            // Logging must never break polling.
        }
    }

    public void Error(string message)
    {
        try
        {
            var path = Path.Combine(LogDirectory, "errors.log");
            File.AppendAllText(path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{message}{Environment.NewLine}");
        }
        catch
        {
            // Ignore. Again.
        }
    }
}

public static class ModeNames
{
    public static string Name(int mode) => mode switch
    {
        1 => "Silent",
        2 => "Extreme",
        _ => "Custom"
    };

    public static string Description(int mode) => mode switch
    {
        1 => "Quiet, low-noise fan and pump curve.",
        2 => "Maximum cooling performance.",
        _ => "User-defined setpoint and regulation."
    };
}
