using AntecChillControl.Models;

namespace AntecChillControl.Services;

public readonly record struct TelemetryStats(double Min, double Max, double Average, int Count)
{
    public static TelemetryStats Empty { get; } = new(double.NaN, double.NaN, double.NaN, 0);
    public bool HasData => Count > 0;
}

/// Testing sample
public sealed class TelemetryHub
{
    private const int MaxSamples = 7200;
    private readonly object _gate = new();
    private readonly Queue<TelemetrySample> _samples = new();

    public event EventHandler<TelemetrySample>? SampleAdded;

    public void Add(TelemetrySample sample)
    {
        lock (_gate)
        {
            _samples.Enqueue(sample);
            while (_samples.Count > MaxSamples)
                _samples.Dequeue();
        }

        SampleAdded?.Invoke(this, sample);
    }

    public TelemetrySample? Latest
    {
        get
        {
            lock (_gate)
                return _samples.Count > 0 ? _samples.Last() : null;
        }
    }

    public IReadOnlyList<TelemetrySample> Snapshot()
    {
        lock (_gate)
            return _samples.ToArray();
    }

    public IReadOnlyList<TelemetrySample> Window(TimeSpan span)
    {
        var cutoff = DateTime.Now - span;
        lock (_gate)
            return _samples.Where(s => s.Timestamp >= cutoff).ToArray();
    }

    public TelemetryStats GetStats(TimeSpan span, Func<TelemetrySample, double> selector)
    {
        var cutoff = DateTime.Now - span;
        double min = double.MaxValue, max = double.MinValue, sum = 0;
        var count = 0;

        lock (_gate)
        {
            foreach (var sample in _samples)
            {
                if (sample.Timestamp < cutoff)
                    continue;

                var value = selector(sample);
                if (double.IsNaN(value))
                    continue;

                min = Math.Min(min, value);
                max = Math.Max(max, value);
                sum += value;
                count++;
            }
        }

        return count == 0
            ? TelemetryStats.Empty
            : new TelemetryStats(min, max, sum / count, count);
    }

    public void Clear()
    {
        lock (_gate)
            _samples.Clear();
    }
}
