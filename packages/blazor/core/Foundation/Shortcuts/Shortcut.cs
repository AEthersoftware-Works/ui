namespace UiSdk.Core.Foundation.Shortcuts;

public static class Shortcut
{
    public static bool IsSubmit(string key, bool shift) => key == "Enter" && !shift;

    public static bool IsDismiss(string key) => key == "Escape";
}
