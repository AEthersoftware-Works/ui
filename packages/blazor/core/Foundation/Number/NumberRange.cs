namespace UiSdk.Core.Foundation.Number;

public static class NumberRange
{
    public static double Clamp(double value, double min, double max) =>
        Math.Min(Math.Max(min, max), Math.Max(Math.Min(min, max), value));

    public static double Step(double value, double min, double step)
    {
        if (step <= 0)
        {
            return value;
        }

        return min + Math.Round((value - min) / step) * step;
    }
}
