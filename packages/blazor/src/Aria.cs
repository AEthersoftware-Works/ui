namespace UiSdk.Blazor;

public static class Aria
{
    public static string Flag(bool value) => value ? "true" : "false";

    public static string? Flag(bool? value) => value is null ? null : Flag(value.Value);
}
