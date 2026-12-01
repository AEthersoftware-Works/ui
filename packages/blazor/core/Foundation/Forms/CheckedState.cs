namespace UiSdk.Core.Foundation.Forms;

/// <summary>Checked, unchecked, or indeterminate.</summary>
public readonly struct CheckedState : IEquatable<CheckedState>
{
    public static CheckedState Unchecked { get; } = new(false, false);

    public static CheckedState Checked { get; } = new(true, false);

    public static CheckedState Indeterminate { get; } = new(false, true);

    public bool Value { get; }

    public bool IsIndeterminate { get; }

    private CheckedState(bool value, bool indeterminate)
    {
        IsIndeterminate = indeterminate;
        Value = indeterminate ? false : value;
    }

    public static implicit operator CheckedState(bool value) =>
        value ? Checked : Unchecked;

    public bool Equals(CheckedState other) =>
        Value == other.Value && IsIndeterminate == other.IsIndeterminate;

    public override bool Equals(object? obj) => obj is CheckedState other && Equals(other);

    public override int GetHashCode() => HashCode.Combine(Value, IsIndeterminate);

    public static bool operator ==(CheckedState left, CheckedState right) => left.Equals(right);

    public static bool operator !=(CheckedState left, CheckedState right) => !left.Equals(right);

    public override string ToString() =>
        IsIndeterminate ? "indeterminate" : Value ? "true" : "false";

    public static CheckedState Parse(string saved) =>
        saved == "indeterminate" ? Indeterminate : saved == "true";
}
