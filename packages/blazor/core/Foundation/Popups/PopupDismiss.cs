namespace UiSdk.Core.Foundation.Popups;

public static class PopupDismiss
{
    public static bool AllowsEscape(bool dismissible) => dismissible;

    public static bool AllowsOutsidePress(bool dismissible) => dismissible;
}
