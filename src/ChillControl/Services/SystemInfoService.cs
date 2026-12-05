using System.Management;

namespace AntecChillControl.Services;

public sealed record SystemInfoItem(string Name, string Value);
public sealed record SystemInfoSection(string Title, string Glyph, IReadOnlyList<SystemInfoItem> Items);

public sealed class SystemInfoService
{
    private static readonly HashSet<string> DateProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "ReleaseDate", "InstallDate", "LastBootUpTime"
    };

    private static readonly HashSet<string> KilobyteProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "TotalVisibleMemorySize", "FreePhysicalMemory", "FreeSpaceInPagingFiles", "TotalVirtualMemorySize"
    };

    private static readonly HashSet<string> ByteProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "AdapterRAM"
    };

    private static readonly HashSet<string> MegahertzProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "MaxClockSpeed", "CurrentClockSpeed"
    };

    private static readonly HashSet<string> CacheProperties = new(StringComparer.OrdinalIgnoreCase)
    {
        "L2CacheSize", "L3CacheSize"
    };

    public Task<IReadOnlyList<SystemInfoSection>> CollectAsync(CancellationToken ct = default)
        => Task.Run(Collect, ct);

    private static IReadOnlyList<SystemInfoSection> Collect()
    {
        var sections = new List<SystemInfoSection>();

        sections.AddRange(Query("Processor", "\uE950", "Win32_Processor",
            ("Name", "Model"),
            ("Manufacturer", "Manufacturer"),
            ("NumberOfCores", "Cores"),
            ("NumberOfLogicalProcessors", "Logical processors"),
            ("MaxClockSpeed", "Max clock"),
            ("CurrentClockSpeed", "Current clock"),
            ("L2CacheSize", "L2 cache"),
            ("L3CacheSize", "L3 cache"),
            ("SocketDesignation", "Socket"),
            ("ProcessorId", "Processor ID")));

        sections.AddRange(Query("BIOS", "\uE770", "Win32_BIOS",
            ("Manufacturer", "Manufacturer"),
            ("Name", "Name"),
            ("SMBIOSBIOSVersion", "SMBIOS version"),
            ("Version", "Version"),
            ("ReleaseDate", "Release date"),
            ("SerialNumber", "Serial number")));

        sections.AddRange(Query("Motherboard", "\uE964", "Win32_BaseBoard",
            ("Manufacturer", "Manufacturer"),
            ("Product", "Product"),
            ("Version", "Version"),
            ("SerialNumber", "Serial number")));

        sections.AddRange(Query("Operating system", "\uE7F4", "Win32_OperatingSystem",
            ("Caption", "Edition"),
            ("Version", "Version"),
            ("BuildNumber", "Build"),
            ("OSArchitecture", "Architecture"),
            ("InstallDate", "Installed"),
            ("LastBootUpTime", "Last boot"),
            ("TotalVisibleMemorySize", "Physical memory"),
            ("FreePhysicalMemory", "Free memory")));

        sections.AddRange(Query("Graphics", "\uE7F8", "Win32_VideoController",
            ("Name", "Adapter"),
            ("VideoProcessor", "Processor"),
            ("AdapterRAM", "Memory"),
            ("DriverVersion", "Driver"),
            ("CurrentHorizontalResolution", "Horizontal resolution"),
            ("CurrentVerticalResolution", "Vertical resolution"),
            ("CurrentRefreshRate", "Refresh rate")));

        sections.AddRange(Query("Audio", "\uE767", "Win32_SoundDevice",
            ("Name", "Device"),
            ("Manufacturer", "Manufacturer"),
            ("Status", "Status")));

        return sections;
    }

    private static IEnumerable<SystemInfoSection> Query(
        string title,
        string glyph,
        string wmiClass,
        params (string Property, string Label)[] properties)
    {
        var results = new List<SystemInfoSection>();

        try
        {
            using var searcher = new ManagementObjectSearcher("root\\CIMV2", $"SELECT * FROM {wmiClass}");
            using var collection = searcher.Get();

            var index = 1;
            foreach (ManagementObject item in collection)
            {
                using (item)
                {
                    var values = new List<SystemInfoItem>();
                    foreach (var (property, label) in properties)
                    {
                        var value = SafeGet(item, property);
                        if (!string.IsNullOrWhiteSpace(value))
                            values.Add(new SystemInfoItem(label, value));
                    }

                    if (values.Count > 0)
                    {
                        var sectionTitle = index > 1 ? $"{title} #{index}" : title;
                        results.Add(new SystemInfoSection(sectionTitle, glyph, values));
                    }

                    index++;
                }
            }
        }
        catch (Exception ex)
        {
            results.Add(new SystemInfoSection(title, glyph,
                new[] { new SystemInfoItem("Unavailable", ex.Message) }));
        }

        return results;
    }

    private static string SafeGet(ManagementBaseObject item, string property)
    {
        try
        {
            var value = item[property];
            return Format(property, value);
        }
        catch
        {
            return string.Empty;
        }
    }

    private static string Format(string property, object? value)
    {
        if (value is null)
            return string.Empty;

        if (DateProperties.Contains(property) && value is string dateText)
        {
            try
            {
                return ManagementDateTimeConverter.ToDateTime(dateText).ToString("yyyy-MM-dd HH:mm");
            }
            catch
            {
                return dateText;
            }
        }

        if (KilobyteProperties.Contains(property) && TryToDouble(value, out var kilobytes))
            return $"{kilobytes / 1024.0 / 1024.0:0.0} GB";

        if (ByteProperties.Contains(property) && TryToDouble(value, out var bytes))
        {
            if (bytes <= 0)
                return string.Empty;
            return $"{bytes / 1024.0 / 1024.0 / 1024.0:0.0} GB";
        }

        if (MegahertzProperties.Contains(property) && TryToDouble(value, out var mhz))
            return $"{mhz:0} MHz";

        if (CacheProperties.Contains(property) && TryToDouble(value, out var cacheKb))
            return cacheKb <= 0 ? string.Empty : $"{cacheKb / 1024.0:0.0} MB";

        if (value is Array array)
            return string.Join(", ", array.Cast<object>().Select(v => v?.ToString()).Where(v => !string.IsNullOrWhiteSpace(v)));

        return value.ToString()?.Trim() ?? string.Empty;
    }

    private static bool TryToDouble(object value, out double result)
    {
        try
        {
            result = Convert.ToDouble(value);
            return true;
        }
        catch
        {
            result = 0;
            return false;
        }
    }
}
