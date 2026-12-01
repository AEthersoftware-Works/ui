namespace UiSdk.Core.Foundation.Text;

public static class TextValue
{
    public static string? Commit(string? text, bool readOnly, bool disabled) =>
        readOnly || disabled ? null : text ?? "";
}
