using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum RatingValueChangeReason
{
    ItemPress,
    Imperative,
}

public delegate void RatingValueChangeHandler(
    int? value,
    ChangeDetails<RatingValueChangeReason> details
);

public sealed class RatingControl
{
    private readonly Store<RatingState> _store = new(new RatingState());
    private RatingValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public RatingState State => _store.Get();

    public void Configure(
        bool controlled,
        int? value,
        int? defaultValue,
        int max,
        bool disabled,
        bool readOnly,
        RatingValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = controlled ? value : _started ? current.Value : defaultValue;
        _started = true;
        _store.Set(
            new RatingState
            {
                Value = next,
                Max = Math.Max(1, max),
                IsDisabled = disabled,
                IsReadOnly = readOnly,
            }
        );
    }

    public int? GetValue() => State.Value;

    public bool SetValue(int? value, RatingValueChangeReason reason = RatingValueChangeReason.Imperative) =>
        Commit(value, reason, fromItem: false);

    public bool Press(int value)
    {
        int? next = State.Value == value ? null : value;
        return Commit(next, RatingValueChangeReason.ItemPress, fromItem: true);
    }

    private bool Commit(int? value, RatingValueChangeReason reason, bool fromItem)
    {
        var state = State;
        if (fromItem && (state.IsDisabled || state.IsReadOnly))
        {
            return false;
        }

        if (value is < 1)
        {
            value = null;
        }
        else if (value > state.Max)
        {
            value = state.Max;
        }

        if (state.Value == value)
        {
            return false;
        }

        var details = new ChangeDetails<RatingValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(value, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(
            new RatingState
            {
                Value = value,
                Max = state.Max,
                IsDisabled = state.IsDisabled,
                IsReadOnly = state.IsReadOnly,
            }
        );
        return true;
    }
}

public sealed class RatingState
{
    public int? Value { get; init; }

    public int Max { get; init; } = 5;

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
