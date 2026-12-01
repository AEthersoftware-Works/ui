using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Forms;

public enum CheckboxGroupValueChangeReason
{
    ItemPress,
    Imperative,
}

public sealed class CheckboxGroupChangeOptions
{
    public CheckboxGroupValueChangeReason Reason { get; init; } =
        CheckboxGroupValueChangeReason.Imperative;
}

public delegate void CheckboxGroupValueChangeHandler(
    IReadOnlyList<string> value,
    ChangeDetails<CheckboxGroupValueChangeReason> details
);

public sealed class CheckboxGroupControl
{
    private readonly Store<CheckboxGroupState> _store = new(new CheckboxGroupState());
    private CheckboxGroupValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public CheckboxGroupState State => _store.Get();

    public void Configure(
        bool controlled,
        IReadOnlyList<string>? value,
        IReadOnlyList<string>? defaultValue,
        bool disabled,
        bool readOnly,
        CheckboxGroupValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = controlled ? value ?? [] : _started ? current.Value : defaultValue ?? [];
        _started = true;
        _store.Set(
            new CheckboxGroupState
            {
                Value = next.Distinct().ToArray(),
                IsDisabled = disabled,
                IsReadOnly = readOnly,
            }
        );
    }

    public IReadOnlyList<string> GetValue() => State.Value;

    public bool IsChecked(string value) => State.Value.Contains(value);

    public bool Toggle(string value)
    {
        if (State.IsDisabled || State.IsReadOnly)
        {
            return false;
        }

        var next = IsChecked(value)
            ? State.Value.Where(item => item != value).ToArray()
            : State.Value.Append(value).ToArray();
        return Commit(next, CheckboxGroupValueChangeReason.ItemPress);
    }

    public bool SetValue(IReadOnlyList<string> value, CheckboxGroupChangeOptions? options = null) =>
        Commit(value.Distinct().ToArray(), options?.Reason ?? CheckboxGroupValueChangeReason.Imperative);

    private bool Commit(IReadOnlyList<string> value, CheckboxGroupValueChangeReason reason)
    {
        if (State.Value.Count == value.Count && State.Value.All(value.Contains))
        {
            return false;
        }

        var details = new ChangeDetails<CheckboxGroupValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(value, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        var state = State;
        _store.Set(
            new CheckboxGroupState
            {
                Value = value,
                IsDisabled = state.IsDisabled,
                IsReadOnly = state.IsReadOnly,
            }
        );
        return true;
    }
}

public sealed class CheckboxGroupState
{
    public IReadOnlyList<string> Value { get; init; } = [];

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
