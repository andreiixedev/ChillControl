using System.Diagnostics;
using AntecChillControl.Interop;
using AntecChillControl.Models;

namespace AntecChillControl.Services;

public sealed class AlarmEventArgs : EventArgs
{
    public required string Title { get; init; }
    public required string Message { get; init; }
    public bool Critical { get; init; }
}

/// Owns the USBXpress handle and the 1 Hz request/response loop that mirrors the packet format of ChillControl V 1.2.
public sealed class DeviceService : IDisposable
{
    private const byte CmdRuntimeSettings = 0x10;
    private const byte CmdUserProfile = 0x12;
    private const byte BootloaderMagic = 153;

    private readonly SettingsService _settingsService;
    private readonly TelemetryHub _telemetry;
    private readonly LogService _log;
    private readonly OemConfig _oem;

    private CancellationTokenSource? _cts;
    private Task? _loop;
    private uint _handle;
    private volatile bool _connected;
    private volatile bool _settingsDirty = true;
    private volatile bool _reconnectRequested;
    private volatile bool _bootloadRequested;
    private TaskCompletionSource<bool>? _bootloaderRequest;
    private DeviceStatus _status = DeviceStatus.Disconnected();
    private readonly Random _random = new();
    private readonly Dictionary<string, DateTime> _lastAlarms = new();

    public DeviceService(SettingsService settingsService, TelemetryHub telemetry, LogService log)
    {
        _settingsService = settingsService;
        _telemetry = telemetry;
        _log = log;
        _oem = OemConfig.Load(AppContext.BaseDirectory);
    }

    public event EventHandler<TelemetrySample>? SampleReceived;
    public event EventHandler<DeviceStatus>? StatusChanged;
    public event EventHandler<AlarmEventArgs>? AlarmTriggered;

    public DeviceStatus Status => _status;
    public TelemetrySample Latest { get; private set; } = TelemetrySample.Empty;

    public static string DllDirectory => AppContext.BaseDirectory;
    public static string BootloaderPath => Path.Combine(AppContext.BaseDirectory, "USBBootloader.exe");

    public void Start()
    {
        if (_loop is not null)
            return;

        _cts = new CancellationTokenSource();
        _loop = Task.Run(() => RunAsync(_cts.Token));
    }

    public void Stop()
    {
        try
        {
            _cts?.Cancel();
            _loop?.Wait(TimeSpan.FromSeconds(3));
        }
        catch
        {
            // Shutdown is best effort for me 
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            _loop = null;
            CloseDevice();
        }
    }

    public void RequestSettingsPush() => _settingsDirty = true;

    public void RequestReconnect() => _reconnectRequested = true;

    public async Task<bool> EnterBootloaderAsync(TimeSpan timeout)
    {
        if (_settingsService.Current.DemoMode)
            return false;

        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        _bootloaderRequest = tcs;
        _bootloadRequested = true;

        var completed = await Task.WhenAny(tcs.Task, Task.Delay(timeout));
        _bootloaderRequest = null;
        return completed == tcs.Task && await tcs.Task;
    }

    public static bool LaunchBootloader()
    {
        try
        {
            var path = BootloaderPath;
            if (!File.Exists(path))
                return false;

            Process.Start(new ProcessStartInfo(path)
            {
                WorkingDirectory = AppContext.BaseDirectory,
                UseShellExecute = true
            });
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static string GetDllVersion()
    {
        try
        {
            int high = 0, low = 0;
            return SiUsbXp.SI_GetDLLVersion(ref high, ref low) == SiUsbXp.SI_SUCCESS
                ? FormatVersion(high, low)
                : "unavailable";
        }
        catch
        {
            return "unavailable";
        }
    }

    public static string GetDriverVersion()
    {
        try
        {
            int high = 0, low = 0;
            if (SiUsbXp.SI_GetDriverVersion(ref high, ref low) == SiUsbXp.SI_SUCCESS)
                return FormatVersion(high, low);
        }
        catch
        {
            // Fall through to the PnP configuration manager.
        }

        return DeviceProperties.GetDriverVersion() ?? "unavailable";
    }

    public static string? GetDriverProvider() => DeviceProperties.GetDriverProvider();

    private static string FormatVersion(int high, int low)
    {
        // USBXpress returns a packed DWORD (0x00030001 -> 3.1) in the first
        // argument on some driver versions, and separate values on others.
        if (low == 0 && high > 0xFFFF)
            return $"{high >> 16}.{high & 0xFFFF}";

        return $"{high}.{low}";
    }

    private async Task RunAsync(CancellationToken ct)
    {
        try
        {
            SiUsbXp.SI_SetTimeouts(5000, 5000);
        }
        catch (Exception ex)
        {
            _log.Error("SI_SetTimeouts: " + ex.Message);
        }

        while (!ct.IsCancellationRequested)
        {
            var settings = _settingsService.Current;

            if (settings.DemoMode)
            {
                if (_connected)
                    CloseDevice();
                SetStatus(new DeviceStatus(true, true, false, "Demo", null));
                var demoSample = RunDemoTick();
                CheckAlarms(settings, demoSample);
                await DelayAsync(1000, ct);
                continue;
            }

            if (_bootloadRequested)
            {
                HandleBootloaderRequest();
                await DelayAsync(1000, ct);
                continue;
            }

            if (_reconnectRequested)
            {
                _reconnectRequested = false;
                CloseDevice();
            }

            if (!_connected)
            {
                if (!TryOpen())
                {
                    await DelayAsync(3000, ct);
                    continue;
                }
            }

            try
            {
                DoCycle();
            }
            catch (Exception ex)
            {
                _log.Error("Polling failed: " + ex.Message);
                SetStatus(DeviceStatus.Disconnected(ex.Message));
                CloseDevice();
                await DelayAsync(3000, ct);
                continue;
            }

            await DelayAsync(1000, ct);
        }

        CloseDevice();
    }

    private static async Task DelayAsync(int milliseconds, CancellationToken ct)
    {
        try
        {
            await Task.Delay(milliseconds, ct);
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown.
        }
    }

    private bool TryOpen()
    {
        try
        {
            int count = 0;
            var status = SiUsbXp.SI_GetNumDevices(ref count);
            if (status != SiUsbXp.SI_SUCCESS)
            {
                SetStatus(DeviceStatus.Disconnected(SiUsbXp.StatusText(status)));
                return false;
            }

            for (var i = 0; i < count; i++)
            {
                var name = SiUsbXp.ReadProductString(i);
                if (name is null)
                    continue;

                var isBootloader = name.EndsWith(SiUsbXp.BootloaderSuffix, StringComparison.Ordinal);
                if (name != SiUsbXp.DeviceName && !isBootloader)
                    continue;

                if (isBootloader)
                {
                    SetStatus(new DeviceStatus(false, false, true, name, "Device is in firmware update mode."));
                    return false;
                }

                uint handle = 0;
                status = SiUsbXp.SI_Open((uint)i, ref handle);
                if (status != SiUsbXp.SI_SUCCESS || handle == 0)
                {
                    SetStatus(DeviceStatus.Disconnected("Could not open device: " + SiUsbXp.StatusText(status)));
                    return false;
                }

                _handle = handle;
                _connected = true;
                _settingsDirty = true;
                SetStatus(new DeviceStatus(true, false, false, name, null));
                return true;
            }

            SetStatus(DeviceStatus.Disconnected("ChillControl device not found."));
            return false;
        }
        catch (DllNotFoundException)
        {
            SetStatus(DeviceStatus.Disconnected("SiUSBXp.dll was not found next to the application."));
            return false;
        }
        catch (BadImageFormatException)
        {
            SetStatus(DeviceStatus.Disconnected("SiUSBXp.dll is 32-bit; this build must run as x86."));
            return false;
        }
        catch (Exception ex)
        {
            SetStatus(DeviceStatus.Disconnected(ex.Message));
            return false;
        }
    }

    private void CloseDevice()
    {
        if (_handle != 0)
        {
            try
            {
                SiUsbXp.SI_Close(_handle);
            }
            catch
            {
                // Ignore. This.
            }
        }

        _handle = 0;
        _connected = false;
    }

    private void DoCycle()
    {
        var settings = _settingsService.Current;

        WritePacket(BuildRuntimePacket(settings));

        Thread.Sleep(20);

        var response = new byte[SiUsbXp.PacketSize + 1];
        ReadPacket(response);
        var sample = Parse(response);
        Publish(sample);

        if (_settingsDirty)
        {
            Thread.Sleep(20);
            WritePacket(BuildUserProfilePacket(settings));
            _settingsDirty = false;
        }

        CheckAlarms(settings, sample);
    }

    private void WritePacket(byte[] data)
    {
        int written = 0;
        var status = SiUsbXp.SI_Write(_handle, ref data[0], SiUsbXp.PacketSize, ref written, 0);
        if (status != SiUsbXp.SI_SUCCESS || written != SiUsbXp.PacketSize)
        {
            throw new IOException(
                $"USB write failed: {SiUsbXp.StatusText(status)} ({written}/{SiUsbXp.PacketSize} bytes).");
        }
    }

    private void ReadPacket(byte[] data)
    {
        Array.Clear(data, 0, data.Length);
        int read = 0;
        var status = SiUsbXp.SI_Read(_handle, ref data[0], SiUsbXp.PacketSize, ref read, 0);
        if (status != SiUsbXp.SI_SUCCESS || read != SiUsbXp.PacketSize)
        {
            throw new IOException(
                $"USB read failed: {SiUsbXp.StatusText(status)} ({read}/{SiUsbXp.PacketSize} bytes).");
        }
    }

    private byte[] BuildRuntimePacket(AppSettings s)
    {
        var data = new byte[SiUsbXp.PacketSize + 1];
        data[0] = CmdRuntimeSettings;

        if (_oem.Oem == 1)
        {
            data[1] = (byte)_oem.LedR;
            data[2] = (byte)_oem.LedG;
            data[3] = (byte)_oem.LedB;
        }
        else if (!s.LedEnabled)
        {
            // O yea LED
            data[1] = 0;
            data[2] = 0;
            data[3] = 0;
        }
        else
        {
            data[1] = (byte)s.LedR;
            data[2] = (byte)s.LedG;
            data[3] = (byte)s.LedB;
        }

        if (s.RunningMode == 0)
        {
            data[4] = 100;
            data[5] = 100;
        }

        data[6] = (byte)ModeByte(s.RunningMode);
        data[7] = 0;
        return data;
    }

    private byte[] BuildUserProfilePacket(AppSettings s)
    {
        var data = new byte[SiUsbXp.PacketSize + 1];
        data[0] = CmdUserProfile;
        data[1] = (byte)Math.Clamp(Math.Round((double)s.SetpointCelsius), 0, 255);
        data[2] = 45;
        data[3] = 45;
        data[4] = 45;
        data[5] = (byte)ModeByte(s.RunningMode);

        var difference = s.SensorInputCelsius - s.SetpointCelsius;
        data[6] = (byte)(difference <= 0 ? 1 : Math.Clamp(difference, 0, 255));
        data[7] = 2;
        data[8] = 3;
        data[9] = 4;
        return data;
    }

    private byte[] BuildBootloaderPacket(AppSettings s)
    {
        var data = new byte[SiUsbXp.PacketSize + 1];
        data[0] = CmdRuntimeSettings;
        data[1] = 0;
        data[2] = 255;
        data[3] = 0;

        if (s.RunningMode == 0)
        {
            data[4] = 100;
            data[5] = 100;
        }

        data[6] = (byte)ModeByte(s.RunningMode);
        data[7] = BootloaderMagic;
        return data;
    }

    private int ModeByte(int runningMode) => runningMode switch
    {
        2 => 0,
        1 => 1,
        _ => _oem.Oem == 0 ? 2 : 1
    };

    private static TelemetrySample Parse(byte[] data)
    {
        var fanRpm = (long)data[0] * 256 + data[1];
        var pumpRpm = (long)data[8] * 256 + data[9];
        var liquidC = data[10] + data[14] / 10.0;

        // The original application derives the "sound level" gauge from fan RPM. Remeber i decompiled old app.
        var noiseDb = fanRpm * 0.0128 + 12.531;

        return new TelemetrySample(DateTime.Now, liquidC, fanRpm, pumpRpm, noiseDb);
    }

    private void Publish(TelemetrySample sample)
    {
        Latest = sample;
        _telemetry.Add(sample);
        _log.MaybeLog(sample);
        SampleReceived?.Invoke(this, sample);
    }

    private void CheckAlarms(AppSettings s, TelemetrySample sample)
    {
        if (s.Temp1AlarmEnabled &&
            sample.LiquidTempC > s.Temp1AlarmThreshold + s.Temp1AlarmTolerance)
        {
            RaiseAlarm(
                "Liquid temperature",
                $"Liquid temperature is {s.DisplayTemperature(sample.LiquidTempC):0.0}{s.TemperatureUnit}, " +
                $"above the {s.DisplayTemperature(s.Temp1AlarmThreshold + s.Temp1AlarmTolerance):0.0}{s.TemperatureUnit} limit.",
                critical: true,
                "temp1");
        }

        if (s.Fan1AlarmEnabled &&
            sample.FanRpm < s.Fan1AlarmThreshold - s.Fan1AlarmTolerance)
        {
            RaiseAlarm(
                "Fan speed",
                $"Fan speed is {sample.FanRpm:0} RPM, below the {Math.Max(0, s.Fan1AlarmThreshold - s.Fan1AlarmTolerance):0} RPM limit.",
                critical: true,
                "fan1");
        }

        if (s.Fan2AlarmEnabled &&
            sample.PumpRpm < s.Fan2AlarmThreshold - s.Fan2AlarmTolerance)
        {
            RaiseAlarm(
                "Pump speed",
                $"Pump speed is {sample.PumpRpm:0} RPM, below the {Math.Max(0, s.Fan2AlarmThreshold - s.Fan2AlarmTolerance):0} RPM limit.",
                critical: true,
                "fan2");
        }
    }

    private void RaiseAlarm(string title, string message, bool critical, string key)
    {
        var now = DateTime.UtcNow;
        if (_lastAlarms.TryGetValue(key, out var last) && (now - last).TotalSeconds < 60)
            return;

        _lastAlarms[key] = now;
        AlarmTriggered?.Invoke(this, new AlarmEventArgs
        {
            Title = title,
            Message = message,
            Critical = critical
        });
    }

    private TelemetrySample RunDemoTick()
    {
        var fan = _random.Next(1150, 1500);
        var pump = _random.Next(2000, 2200);
        var temp = _random.Next(250, 320) / 10.0;
        var noise = fan * 0.0128 + 12.531;
        var sample = new TelemetrySample(DateTime.Now, temp, fan, pump, noise);
        Publish(sample);
        return sample;
    }

    private void HandleBootloaderRequest()
    {
        _bootloadRequested = false;

        if (!_connected)
        {
            _bootloaderRequest?.TrySetResult(false);
            return;
        }

        try
        {
            WritePacket(BuildBootloaderPacket(_settingsService.Current));
            Thread.Sleep(100);
            _bootloaderRequest?.TrySetResult(true);
        }
        catch (Exception ex)
        {
            _log.Error("Bootloader request: " + ex.Message);
            _bootloaderRequest?.TrySetResult(false);
        }
        finally
        {
            CloseDevice();
            SetStatus(new DeviceStatus(false, false, true, SiUsbXp.DeviceName, "Firmware update mode requested."));
        }
    }

    private void SetStatus(DeviceStatus status)
    {
        if (_status == status)
            return;

        _status = status;
        StatusChanged?.Invoke(this, status);
    }

    public void Dispose() => Stop();
}
