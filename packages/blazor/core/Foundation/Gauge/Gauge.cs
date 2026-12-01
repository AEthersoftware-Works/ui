namespace UiSdk.Core.Foundation.Gauge;

public enum ProgressStatus
{
    Indeterminate,
    Underway,
    Done,
}

public static class GaugeMath
{
    public static double Percent(double value, double min, double max)
    {
        if (max <= min)
        {
            return 0;
        }

        var clamped = Math.Min(max, Math.Max(min, value));
        return (clamped - min) / (max - min) * 100;
    }

    public static ProgressStatus Status(double? value, double min, double max)
    {
        if (value is null)
        {
            return ProgressStatus.Indeterminate;
        }

        return value >= max ? ProgressStatus.Done : ProgressStatus.Underway;
    }
}
