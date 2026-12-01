namespace UiSdk.Core.Foundation.Date;

public sealed class DateInputControl
{
    public int? Year { get; private set; }

    public int? Month { get; private set; }

    public int? Day { get; private set; }

    public string? Value =>
        Year is int year && Month is int month && Day is int day && IsReal(year, month, day)
            ? new DateOnly(year, month, day).ToString("yyyy-MM-dd")
            : null;

    public void Configure(string? value)
    {
        if (DateOnly.TryParse(value, out var date))
        {
            Year = date.Year;
            Month = date.Month;
            Day = date.Day;
            return;
        }

        Year = Month = Day = null;
    }

    public bool Step(int segment, int delta)
    {
        if (segment == 0)
        {
            Year = Math.Clamp((Year ?? DateTime.Today.Year) + delta, 1, 9999);
        }
        else if (segment == 1)
        {
            Month = ((Month ?? 1) - 1 + delta).Mod(12) + 1;
        }
        else
        {
            Day = ((Day ?? 1) - 1 + delta).Mod(DaysInMonth()) + 1;
        }

        return Value is not null;
    }

    public void Type(int segment, string digits)
    {
        if (!int.TryParse(digits, out var number))
        {
            return;
        }

        if (segment == 0)
        {
            Year = Math.Clamp(number, 1, 9999);
        }
        else if (segment == 1)
        {
            Month = Math.Clamp(number, 1, 12);
        }
        else
        {
            Day = Math.Clamp(number, 1, DaysInMonth());
        }
    }

    private int DaysInMonth() => DateTime.DaysInMonth(Year ?? DateTime.Today.Year, Month ?? 1);

    private static bool IsReal(int year, int month, int day) =>
        month is >= 1 and <= 12 && day >= 1 && day <= DateTime.DaysInMonth(year, month);
}

file static class DateMath
{
    public static int Mod(this int value, int length)
    {
        var remainder = value % length;
        return remainder < 0 ? remainder + length : remainder;
    }
}
