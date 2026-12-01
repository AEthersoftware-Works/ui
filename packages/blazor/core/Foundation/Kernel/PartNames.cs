namespace UiSdk.Core.Foundation.Kernel;

public static class PartNames
{
    public static string For(string primitive, string? part = null) =>
        string.IsNullOrEmpty(part) || part == "root" ? primitive : $"{primitive}-{part}";
}
