namespace UiSdk.Core.Foundation.Forms;

public static class FormAssociation
{
    public static bool IsDisabled(bool disabled, bool fieldsetDisabled) => disabled || fieldsetDisabled;

    public static bool KeepsValueOnReset(bool controlled) => controlled;
}
