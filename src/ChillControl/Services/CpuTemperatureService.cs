namespace AntecChillControl.Services;

/// <summary>
/// Native CPU temperature service.
///
/// The value comes from the CPU's own digital thermal sensor, read from the
/// model-specific registers through the signed PawnIO kernel driver. Nothing is
/// read from Core Temp, LibreHardwareMonitor, OpenHardwareMonitor or any other
/// running application, and the service reports "unavailable" when the sensor
/// cannot be reached (driver missing, not elevated, unsupported CPU).
/// </summary>
public sealed class CpuTemperatureService : IDisposable
{
    private readonly SettingsService _settings;
    private readonly Random _random = new();
    private readonly object _sync = new();
    private readonly MsrCpuTemperatureReader _reader = new();

    private CancellationTokenSource? _cts;
    private Task? _loop;
    private double? _celsius;
    private string _source = "unavailable";
    private string _status = "Starting CPU sensor...";
    private string? _cpuName;
    private int _demoCelsius = 38;

    public CpuTemperatureService(SettingsService settings)
    {
        _settings = settings;
    }

    public event EventHandler? Changed;

    public double? Celsius
    {
        get
        {
            lock (_sync)
                return _celsius;
        }
    }

    public string Source
    {
        get
        {
            lock (_sync)
                return _source;
        }
    }

    /// <summary>Human-readable reason for the current state, shown in Settings.</summary>
    public string Status
    {
        get
        {
            lock (_sync)
                return _status;
        }
    }

    public string? CpuName
    {
        get
        {
            lock (_sync)
                return _cpuName;
        }
    }

    public bool Available => Celsius.HasValue;

    public void Start()
    {
        if (_loop is not null)
            return;

        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => PollAsync(_cts.Token));
    }

    public void Stop()
    {
        try
        {
            _cts?.Cancel();
            _loop?.Wait(TimeSpan.FromSeconds(2));
        }
        catch
        {
            // Shutdown is best effort.
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            _loop = null;
            _reader.Dispose();
        }
    }

    /// <summary>
    /// Re-opens the sensor driver and samples immediately. Called after the
    /// PawnIO driver has been installed or repaired from Settings.
    /// </summary>
    public void Retry()
    {
        _reader.Reset();

        if (_settings.Current.DemoMode)
            return;

        if (_reader.TryRead(out var celsius))
            Publish(celsius, "PawnIO / MSR", _reader.CpuName, _reader.Status);
        else
            Publish(null, "unavailable", _reader.CpuName, _reader.Status);
    }

    private async Task PollAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            double? value;
            string source;
            string status;
            string? cpuName;

            if (_settings.Current.DemoMode)
            {
                _demoCelsius = Math.Clamp(_demoCelsius + _random.Next(-1, 2), 34, 52);
                value = _demoCelsius;
                source = "Demo";
                status = "Demo mode - no hardware sensor is read.";
                cpuName = null;
            }
            else if (_reader.TryRead(out var celsius))
            {
                value = celsius;
                source = "PawnIO / MSR";
                status = _reader.Status;
                cpuName = _reader.CpuName;
            }
            else
            {
                value = null;
                source = "unavailable";
                status = _reader.Status;
                cpuName = _reader.CpuName;
            }

            Publish(value, source, cpuName, status);

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private void Publish(double? value, string source, string? cpuName, string status)
    {
        var rounded = value is { } v ? Math.Round(v, 1) : (double?)null;

        lock (_sync)
        {
            if (Nullable.Equals(rounded, _celsius) && source == _source &&
                cpuName == _cpuName && status == _status)
                return;

            _celsius = rounded;
            _source = source;
            _cpuName = cpuName;
            _status = status;
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => Stop();
}
