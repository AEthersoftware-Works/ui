using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum ToggleValueChangeReason
{
    Press,
    Imperative,
}

public sealed class ToggleChangeOptions
{
    public ToggleValueChangeReason Reason { get; init; } = ToggleValueChangeReason.Imperative;
}

public delegate void ToggleValueChangeHandler(
    IReadOnlyList<string> value,
    ChangeDetails<ToggleValueChangeReason> details
);

public sealed class ToggleGroupControl
{
    private readonly Store<ToggleGroupState> _store = new(new ToggleGroupState());
    private ToggleValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public ToggleGroupState State => _store.Get();

    public void Configure(
        bool controlled,
        IReadOnlyList<string>? value,
        IReadOnlyList<string>? defaultValue,
        bool multiple,
        bool disabled,
        ToggleValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = Normalize(
            controlled ? value ?? [] : _started ? current.Value : defaultValue ?? [],
            multiple
        );
        _started = true;
        _store.Set(new ToggleGroupState { Value = next, Multiple = multiple, IsDisabled = disabled });
    }

    public IReadOnlyList<string> GetValue() => State.Value;

    public bool IsPressed(string value) => State.Value.Contains(value);

    public bool Toggle(string value, ToggleChangeOptions? options = null)
    {
        var next = IsPressed(value)
            ? State.Value.Where(item => item != value).ToArray()
            : State.Multiple
                ? State.Value.Append(value).Distinct().ToArray()
                : new[] { value };
        return Commit(next, options?.Reason ?? ToggleValueChangeReason.Press, fromItem: true);
    }

    public bool SetValue(IReadOnlyList<string> value, ToggleChangeOptions? options = null) =>
        Commit(Normalize(value, State.Multiple), options?.Reason ?? ToggleValueChangeReason.Imperative, fromItem: false);

    private bool Commit(IReadOnlyList<string> value, ToggleValueChangeReason reason, bool fromItem)
    {
        var state = State;
        if (fromItem && state.IsDisabled)
        {
            return false;
        }

        if (state.Value.Count == value.Count && state.Value.All(value.Contains))
        {
            return false;
        }

        var details = new ChangeDetails<ToggleValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(value, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(new ToggleGroupState { Value = value, Multiple = state.Multiple, IsDisabled = state.IsDisabled });
        return true;
    }

    private static IReadOnlyList<string> Normalize(IReadOnlyList<string> value, bool multiple) =>
        multiple ? value.Distinct().ToArray() : value.Take(1).ToArray();
}

public sealed class ToggleGroupState
{
    public IReadOnlyList<string> Value { get; init; } = [];

    public bool Multiple { get; init; }

    public bool IsDisabled { get; init; }
}
