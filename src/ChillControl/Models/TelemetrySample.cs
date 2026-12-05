namespace AntecChillControl.Models;

/// Testing the GUI app
public readonly record struct TelemetrySample(
    DateTime Timestamp,
    double LiquidTempC,
    double FanRpm,
    double PumpRpm,
    double NoiseDb)
{
    public double TempFor(bool fahrenheit)
        => fahrenheit ? LiquidTempC * 9.0 / 5.0 + 32.0 : LiquidTempC;

    public static TelemetrySample Empty { get; } =
        new(DateTime.Now, double.NaN, double.NaN, double.NaN, double.NaN);
}
