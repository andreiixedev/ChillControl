using Windows.UI;

namespace AntecChillControl.Models;

public sealed class ChartSeries
{
    public string Name { get; init; } = string.Empty;
    public Color Color { get; init; }
    public IReadOnlyList<(DateTime Time, double Value)> Points { get; init; } =
        Array.Empty<(DateTime, double)>();
}
