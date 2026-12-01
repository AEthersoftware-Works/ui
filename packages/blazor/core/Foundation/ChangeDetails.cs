using UiSdk.Core.Foundation.Kernel;

namespace UiSdk.Core.Foundation;

public static class CheckboxChangeReason
{
    public const string Press = "press";
    public const string Reset = "reset";
    public const string Restore = "restore";
    public const string Imperative = "imperative";
}

public sealed class ChangeDetails<TReason>
    where TReason : notnull
{
    public required TReason Reason { get; init; }

    public ChangeSource Source { get; init; } = ChangeSource.Programmatic;

    public bool IsCanceled { get; private set; }

    public void Cancel() => IsCanceled = true;
}

public sealed class CheckboxChangeOptions
{
    public string Reason { get; init; } = CheckboxChangeReason.Imperative;
}
