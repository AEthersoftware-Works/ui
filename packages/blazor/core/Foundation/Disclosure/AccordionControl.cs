using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Disclosure;

public sealed class AccordionState
{
    public IReadOnlyList<string> Value { get; init; } = [];

    public bool Multiple { get; init; }

    public bool Collapsible { get; init; } = true;

    public bool IsDisabled { get; init; }
}

public sealed class AccordionChangeOptions
{
    public AccordionValueChangeReason Reason { get; init; } =
        AccordionValueChangeReason.Imperative;
}

public delegate void AccordionValueChangeHandler(
    IReadOnlyList<string> value,
    ChangeDetails<AccordionValueChangeReason> details
);

public sealed class AccordionControl
{
    private readonly Store<AccordionState> _store = new(new AccordionState());
    private AccordionValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;
    private readonly Dictionary<string, Action> _focus = [];

    public AccordionState State => _store.Get();

    public void Configure(
        bool controlled,
        IReadOnlyList<string>? value,
        IReadOnlyList<string>? defaultValue,
        bool multiple,
        bool collapsible,
        bool isDisabled,
        AccordionValueChangeHandler? onValueChange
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
        _store.Set(
            new AccordionState
            {
                Value = next,
                Multiple = multiple,
                Collapsible = collapsible,
                IsDisabled = isDisabled,
            }
        );
    }

    public IReadOnlyList<string> GetValue() => State.Value;

    public bool IsOpen(string value) => State.Value.Contains(value);

    public bool SetValue(IReadOnlyList<string> value, AccordionChangeOptions? options = null) =>
        Commit(
            Normalize(value, State.Multiple),
            options?.Reason ?? AccordionValueChangeReason.Imperative,
            fromTrigger: false
        );

    public bool Open(string value, AccordionChangeOptions? options = null) =>
        SetValue(Next(State, value, open: true), options);

    public bool Close(string value, AccordionChangeOptions? options = null)
    {
        if (MustStayOpen(value))
        {
            return false;
        }

        return SetValue(Next(State, value, open: false), options);
    }

    public bool Toggle(string value, AccordionChangeOptions? options = null)
    {
        var open = !IsOpen(value);
        if (!open && MustStayOpen(value))
        {
            return false;
        }

        return SetValue(Next(State, value, open), options);
    }

    public bool Press(string value) =>
        Commit(
            MustStayOpen(value) ? State.Value : Next(State, value, !IsOpen(value)),
            AccordionValueChangeReason.TriggerPress,
            fromTrigger: true
        );

    public bool OpenAll(AccordionChangeOptions? options = null)
    {
        if (!State.Multiple)
        {
            return false;
        }

        return SetValue(_focus.Keys.ToArray(), options);
    }

    public bool CloseAll(AccordionChangeOptions? options = null)
    {
        if (!State.Multiple && !State.Collapsible)
        {
            return false;
        }

        return SetValue([], options);
    }

    public void Focus(string? value = null)
    {
        if (value is not null && _focus.TryGetValue(value, out var focus))
        {
            focus();
            return;
        }

        _focus.Values.FirstOrDefault()?.Invoke();
    }

    public void Register(string value, Action focus) => _focus[value] = focus;

    public void Unregister(string value) => _focus.Remove(value);

    public bool MustStayOpen(string value) =>
        !State.Multiple && !State.Collapsible && IsOpen(value) && State.Value.Count == 1;

    private bool Commit(
        IReadOnlyList<string> value,
        AccordionValueChangeReason reason,
        bool fromTrigger
    )
    {
        var state = State;
        if (fromTrigger && state.IsDisabled)
        {
            return false;
        }

        if (Same(state.Value, value))
        {
            return false;
        }

        var details = new ChangeDetails<AccordionValueChangeReason> { Reason = reason };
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
            new AccordionState
            {
                Value = value,
                Multiple = state.Multiple,
                Collapsible = state.Collapsible,
                IsDisabled = state.IsDisabled,
            }
        );
        return true;
    }

    private static IReadOnlyList<string> Next(AccordionState state, string value, bool open)
    {
        if (!open)
        {
            return state.Value.Where(item => item != value).ToArray();
        }

        return state.Multiple ? state.Value.Append(value).Distinct().ToArray() : [value];
    }

    private static IReadOnlyList<string> Normalize(IReadOnlyList<string> value, bool multiple) =>
        multiple ? value.Distinct().ToArray() : value.Take(1).ToArray();

    private static bool Same(IReadOnlyList<string> left, IReadOnlyList<string> right) =>
        left.Count == right.Count && left.All(right.Contains);
}

public sealed class AccordionController
{
    private AccordionControl? _control;

    public static AccordionController Create() => new();

    public IReadOnlyList<string> GetValue() => _control?.GetValue() ?? [];

    public bool IsOpen(string value) => _control?.IsOpen(value) ?? false;

    public bool SetValue(IReadOnlyList<string> value, AccordionChangeOptions? options = null) =>
        _control?.SetValue(value, options) ?? false;

    public bool Open(string value, AccordionChangeOptions? options = null) =>
        _control?.Open(value, options) ?? false;

    public bool Close(string value, AccordionChangeOptions? options = null) =>
        _control?.Close(value, options) ?? false;

    public bool Toggle(string value, AccordionChangeOptions? options = null) =>
        _control?.Toggle(value, options) ?? false;

    public bool OpenAll(AccordionChangeOptions? options = null) =>
        _control?.OpenAll(options) ?? false;

    public bool CloseAll(AccordionChangeOptions? options = null) =>
        _control?.CloseAll(options) ?? false;

    public void Focus(string? value = null) => _control?.Focus(value);

    internal void Attach(AccordionControl control) => _control = control;

    internal void Detach(AccordionControl control)
    {
        if (_control == control)
        {
            _control = null;
        }
    }
}
