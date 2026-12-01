using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum RadioValueChangeReason
{
    ItemPress,
    Imperative,
}

public sealed class RadioChangeOptions
{
    public RadioValueChangeReason Reason { get; init; } = RadioValueChangeReason.Imperative;
}

public delegate void RadioValueChangeHandler(
    string? value,
    ChangeDetails<RadioValueChangeReason> details
);

public sealed class RadioGroupControl
{
    private readonly Store<RadioState> _store = new(new RadioState());
    private RadioValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public RadioState State => _store.Get();

    public void Configure(
        bool controlled,
        string? value,
        string? defaultValue,
        bool disabled,
        bool readOnly,
        RadioValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = controlled ? value : _started ? current.Value : defaultValue;
        _started = true;
        _store.Set(
            new RadioState
            {
                Value = next,
                IsDisabled = disabled,
                IsReadOnly = readOnly,
            }
        );
    }

    public string? GetValue() => State.Value;

    public bool IsChecked(string value) => State.Value == value;

    public bool SetValue(string? value, RadioChangeOptions? options = null) =>
        Commit(value, options?.Reason ?? RadioValueChangeReason.Imperative, fromItem: false);

    public bool Press(string value) =>
        Commit(value, RadioValueChangeReason.ItemPress, fromItem: true);

    private bool Commit(string? value, RadioValueChangeReason reason, bool fromItem)
    {
        var state = State;
        if (fromItem && (state.IsDisabled || state.IsReadOnly))
        {
            return false;
        }

        if (state.Value == value)
        {
            return false;
        }

        var details = new ChangeDetails<RadioValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(value, details);
        if (details.IsCanceled)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(
            new RadioState
            {
                Value = value,
                IsDisabled = state.IsDisabled,
                IsReadOnly = state.IsReadOnly,
            }
        );
        return true;
    }
}

public sealed class RadioState
{
    public string? Value { get; init; }

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
