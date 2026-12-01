using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Forms;

public sealed class ToggleState
{
    public CheckedState Checked { get; init; }

    public CheckedState Initial { get; init; }

    public bool Disabled { get; init; }

    public bool ReadOnly { get; init; }

    public bool Required { get; init; }

    public string? Name { get; init; }

    public string Value { get; init; } = "on";

    public bool FormDisabled { get; init; }

    public bool IsDisabled => FormAssociation.IsDisabled(Disabled, FormDisabled);
}

public sealed class CheckboxSnapshot
{
    public required bool Checked { get; init; }

    public required bool Indeterminate { get; init; }

    public required bool Disabled { get; init; }

    public required bool ReadOnly { get; init; }

    public required bool Required { get; init; }
}

public delegate void CheckedChangeHandler(
    CheckedState checkedState,
    ChangeDetails<string> details
);

public sealed class ToggleControl
{
    private readonly Store<ToggleState> _store;
    private readonly bool _allowIndeterminate;
    private CheckedChangeHandler? _onCheckedChange;
    private Action? _focus;
    private bool _controlled;
    private bool _started;

    public ToggleControl(bool allowIndeterminate)
    {
        _allowIndeterminate = allowIndeterminate;
        _store = new Store<ToggleState>(new ToggleState());
    }

    public ToggleState State => _store.Get();

    public CheckboxSnapshot Snapshot
    {
        get
        {
            var state = State;
            return new CheckboxSnapshot
            {
                Checked = state.Checked == CheckedState.Checked,
                Indeterminate = state.Checked.IsIndeterminate,
                Disabled = state.IsDisabled,
                ReadOnly = state.ReadOnly,
                Required = state.Required,
            };
        }
    }

    public void Configure(
        bool controlled,
        CheckedState controlledValue,
        CheckedState defaultChecked,
        bool disabled,
        bool readOnly,
        bool required,
        string? name,
        string value,
        CheckedChangeHandler? onCheckedChange,
        Action? focus
    )
    {
        _controlled = controlled;
        _onCheckedChange = onCheckedChange;
        _focus = focus;
        var current = State;
        var initial = _started ? current.Initial : Normalize(defaultChecked);
        var nextChecked = controlled
            ? Normalize(controlledValue)
            : _started
                ? current.Checked
                : initial;
        _started = true;
        _store.Set(
            new ToggleState
            {
                Checked = nextChecked,
                Initial = initial,
                Disabled = disabled,
                ReadOnly = readOnly,
                Required = required,
                Name = name,
                Value = string.IsNullOrEmpty(value) ? "on" : value,
                FormDisabled = current.FormDisabled,
            }
        );
    }

    public CheckedState GetChecked() => State.Checked;

    public bool SetChecked(CheckedState checkedState, CheckboxChangeOptions? options = null) =>
        Commit(Normalize(checkedState), options?.Reason ?? CheckboxChangeReason.Imperative, ignoreGuards: false);

    public bool Toggle(CheckboxChangeOptions? options = null) =>
        SetChecked(State.Checked != CheckedState.Checked, options);

    public void Focus() => _focus?.Invoke();

    public void Reset()
    {
        if (_controlled)
        {
            return;
        }

        Commit(State.Initial, CheckboxChangeReason.Reset, ignoreGuards: true);
    }

    public void Restore(string saved) =>
        Commit(CheckedState.Parse(saved), CheckboxChangeReason.Restore, ignoreGuards: true);

    public Action Subscribe(StoreListener listener) => _store.Subscribe(listener);

    private bool Commit(CheckedState next, string reason, bool ignoreGuards)
    {
        var state = State;
        if (!ignoreGuards && (state.IsDisabled || state.ReadOnly))
        {
            return false;
        }

        next = Normalize(next);
        if (state.Checked == next)
        {
            return false;
        }

        var details = new ChangeDetails<string> { Reason = reason };
        _onCheckedChange?.Invoke(next, details);
        if (details.IsCanceled)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(Copy(state, next));
        return true;
    }

    private CheckedState Normalize(CheckedState value) =>
        !_allowIndeterminate && value.IsIndeterminate ? CheckedState.Checked : value;

    private static ToggleState Copy(ToggleState state, CheckedState next) =>
        new()
        {
            Checked = next,
            Initial = state.Initial,
            Disabled = state.Disabled,
            ReadOnly = state.ReadOnly,
            Required = state.Required,
            Name = state.Name,
            Value = state.Value,
            FormDisabled = state.FormDisabled,
        };
}
