using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;

namespace AntecChillControl.Services;

/// <summary>
/// Reads the Intel digital thermal sensor (DTS) straight from the CPU's
/// model-specific registers through the signed PawnIO driver.
///
/// This is the same mechanism Core Temp uses through ALSysIO: the distance to
/// TjMax in <c>IA32_THERM_STATUS</c> (0x19C) is subtracted from the target
/// temperature in <c>IA32_TEMPERATURE_TARGET</c> (0x1A2). No other application
/// has to be running, and no value is invented when the sensor is unavailable.
/// </summary>
internal sealed class MsrCpuTemperatureReader : IDisposable
{
    private const uint MsrIa32TemperatureTarget = 0x1A2;
    private const uint MsrIa32ThermStatus = 0x19C;
    private const uint MsrIa32PackageThermStatus = 0x1B1;

    private const string ModuleResourceName = "AntecChillControl.Resources.PawnIo.IntelMSR.bin";

    private readonly object _sync = new();

    private PawnIoDevice? _device;
    private string? _cpuName;
    private string _status = "CPU sensor has not been initialised yet.";
    private long _nextLoadAttempt;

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

    /// <summary>
    /// Samples every logical processor and returns the hottest core in Celsius.
    /// Returns false when the driver cannot be used or the sensor is not valid.
    /// </summary>
    public bool TryRead(out double celsius)
    {
        celsius = 0;

        lock (_sync)
        {
            if (_cpuName is null)
                _cpuName = ReadProcessorName();

            if (!EnsureDevice())
                return false;

            var tjMax = ReadTjMax();
            var cores = Math.Min(Environment.ProcessorCount, IntPtr.Size * 8);
            var hottest = double.MinValue;

            for (var core = 0; core < cores; core++)
            {
                if (!TryReadMsrOnCore(MsrIa32ThermStatus, core, out var value))
                    continue;

                if ((value & 0x8000_0000UL) == 0)
                    continue; // Bit 31: reading valid.

                var distance = (int)((value >> 16) & 0x7F);
                var temperature = tjMax - distance;
                if (IsPlausible(temperature))
                    hottest = Math.Max(hottest, temperature);
            }

            if (hottest <= double.MinValue &&
                TryReadMsr(MsrIa32PackageThermStatus, out var package) &&
                (package & 0x8000_0000UL) != 0)
            {
                var distance = (int)((package >> 16) & 0x7F);
                var temperature = tjMax - distance;
                if (IsPlausible(temperature))
                    hottest = temperature;
            }

            if (hottest <= double.MinValue)
            {
                _status = "CPU thermal sensor did not report a valid temperature.";
                return false;
            }

            celsius = hottest;
            _status = "PawnIO / MSR";
            return true;
        }
    }

    private bool EnsureDevice()
    {
        if (_device is { IsOpen: true })
            return true;

        _device?.Dispose();
        _device = null;

        if (Environment.TickCount64 < _nextLoadAttempt)
            return false;

        _nextLoadAttempt = Environment.TickCount64 + 10_000;

        if (!PawnIoDevice.IsInstalled)
        {
            _status = "PawnIO sensor driver is not installed. Use Download and install driver in " +
                      "Settings, or install PawnIO from pawnio.eu.";
            return false;
        }

        if (!IsElevated())
        {
            _status = "CPU sensor needs administrator rights. Start ChillControl as administrator.";
            return false;
        }

        var vendor = ReadProcessorVendor();
        if (vendor is not null && !vendor.Contains("Intel", StringComparison.OrdinalIgnoreCase))
        {
            _status = $"CPU temperature is not supported on this processor ({vendor}).";
            return false;
        }

        byte[] module;
        try
        {
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream(ModuleResourceName);
            if (stream is null)
            {
                _status = "The built-in CPU sensor module is missing from this build.";
                return false;
            }

            using var memory = new MemoryStream();
            stream.CopyTo(memory);
            module = memory.ToArray();
        }
        catch
        {
            _status = "The built-in CPU sensor module could not be read.";
            return false;
        }

        _device = PawnIoDevice.TryLoad(module, out var error);
        if (_device is null)
        {
            _status = error;
            return false;
        }

        _status = "PawnIO / MSR";
        return true;
    }

    private int ReadTjMax()
    {
        if (!TryReadMsr(MsrIa32TemperatureTarget, out var value))
            return 100;

        var target = (int)((value >> 16) & 0xFF);
        return target is >= 50 and <= 130 ? target : 100;
    }

    private bool TryReadMsr(uint msr, out ulong value)
    {
        value = 0;
        var device = _device;
        if (device is null || !device.IsOpen)
            return false;

        var result = device.Execute("ioctl_read_msr", [msr], 1);
        if (result.Length < 1)
            return false;

        value = (ulong)result[0];
        return true;
    }

    private bool TryReadMsrOnCore(uint msr, int core, out ulong value)
    {
        value = 0;

        var mask = 1UL << core;
        var affinity = UIntPtr.Size == 8
            ? new UIntPtr(mask)
            : new UIntPtr((uint)mask);

        var thread = GetCurrentThread();
        var previous = SetThreadAffinityMask(thread, affinity);
        try
        {
            return TryReadMsr(msr, out value);
        }
        finally
        {
            if (previous != UIntPtr.Zero)
                SetThreadAffinityMask(thread, previous);
        }
    }

    private static bool IsPlausible(double celsius) => celsius is > -20 and < 150;

    private static bool IsElevated()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

    private static string? ReadProcessorName()
    {
        return ReadProcessorValue("ProcessorNameString");
    }

    private static string? ReadProcessorVendor()
    {
        return ReadProcessorValue("VendorIdentifier");
    }

    private static string? ReadProcessorValue(string name)
    {
        try
        {
            var value = Registry.GetValue(
                @"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0",
                name,
                null) as string;
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        lock (_sync)
        {
            _device?.Dispose();
            _device = null;
        }
    }

    /// <summary>
    /// Drops the current driver handle so the next sample opens the device and
    /// loads the module again. Used after the driver has been (re)installed.
    /// </summary>
    public void Reset()
    {
        lock (_sync)
        {
            _device?.Dispose();
            _device = null;
            _nextLoadAttempt = 0;
            _status = "CPU sensor has not been initialised yet.";
        }
    }

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetCurrentThread();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern UIntPtr SetThreadAffinityMask(IntPtr thread, UIntPtr affinityMask);
}
