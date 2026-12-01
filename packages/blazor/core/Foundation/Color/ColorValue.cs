namespace UiSdk.Core.Foundation.Color;

public static class ColorValue
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "#000000";
        }

        var text = value.Trim();
        if (text.StartsWith('#') && text.Length is 4 or 7)
        {
            return text.Length == 4
                ? $"#{text[1]}{text[1]}{text[2]}{text[2]}{text[3]}{text[3]}"
                : text.ToLowerInvariant();
        }

        return text;
    }
}
