using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Disclosure;

public sealed class TabsState
{
    public string? Value { get; init; }

    public TabsOrientation Orientation { get; init; } = TabsOrientation.Horizontal;

    public TabsActivation Activation { get; init; } = TabsActivation.Automatic;

    public bool IsDisabled { get; init; }
}

public sealed class TabsChangeOptions
{
    public TabsValueChangeReason Reason { get; init; } = TabsValueChangeReason.Imperative;
}

public delegate void TabsValueChangeHandler(
    string? value,
    ChangeDetails<TabsValueChangeReason> details
);

public sealed class TabsControl
{
    private readonly Store<TabsState> _store = new(new TabsState());
    private readonly List<string> _order = [];
    private readonly HashSet<string> _disabled = [];
    private readonly Dictionary<string, Action> _focus = [];
    private TabsValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;
    private string? _pendingDefault;

    public TabsState State => _store.Get();

    public IReadOnlyList<string> Order => _order;

    public void Configure(
        bool controlled,
        string? value,
        string? defaultValue,
        TabsOrientation orientation,
        TabsActivation activation,
        bool isDisabled,
        TabsValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        if (!_started)
        {
            _pendingDefault = defaultValue;
        }

        var next = controlled ? value : _started ? current.Value : defaultValue;
        _started = true;
        _store.Set(
            new TabsState
            {
                Value = Enabled(next) ? next : current.Value,
                Orientation = orientation,
                Activation = activation,
                IsDisabled = isDisabled,
            }
        );
    }

    public string? GetValue() => State.Value;

    public bool SetValue(string? value, TabsChangeOptions? options = null) =>
        Commit(value, options?.Reason ?? TabsValueChangeReason.Imperative, fromTrigger: false);

    public bool Select(string value, TabsChangeOptions? options = null) => SetValue(value, options);

    public bool Press(string value)
    {
        if (_disabled.Contains(value) || State.IsDisabled)
        {
            return false;
        }

        Focus(value);
        return Commit(value, TabsValueChangeReason.ItemPress, fromTrigger: true);
    }

    public bool Move(int step)
    {
        if (_order.Count == 0)
        {
            return false;
        }

        var start = Math.Max(0, _order.IndexOf(State.Value ?? ""));
        for (var offset = 1; offset <= _order.Count; offset++)
        {
            var index = (start + step * offset) % _order.Count;
            if (index < 0)
            {
                index += _order.Count;
            }

            var value = _order[index];
            if (_disabled.Contains(value))
            {
                continue;
            }

            Focus(value);
            if (State.Activation == TabsActivation.Manual)
            {
                return true;
            }

            return Commit(value, TabsValueChangeReason.ListNavigation, fromTrigger: true);
        }

        return false;
    }

    public void Focus(string? value = null)
    {
        var key = value ?? State.Value;
        if (key is not null && _focus.TryGetValue(key, out var focus))
        {
            focus();
            return;
        }

        _focus.Values.FirstOrDefault()?.Invoke();
    }

    public void Register(string value, bool isDisabled, Action focus)
    {
        if (!_order.Contains(value))
        {
            _order.Add(value);
        }

        if (isDisabled)
        {
            _disabled.Add(value);
        }
        else
        {
            _disabled.Remove(value);
        }

        _focus[value] = focus;
        if (!_controlled && State.Value is null && _pendingDefault is null && !_disabled.Contains(value))
        {
            _store.Set(Copy(State, value));
        }
    }

    public void Unregister(string value)
    {
        _order.Remove(value);
        _disabled.Remove(value);
        _focus.Remove(value);
        if (State.Value == value)
        {
            var next = _order.FirstOrDefault(item => !_disabled.Contains(item));
            Commit(next, TabsValueChangeReason.ItemRemoved, fromTrigger: false);
        }
    }

    public bool IsSelected(string value) => State.Value == value;

    public bool IsTabDisabled(string value) => State.IsDisabled || _disabled.Contains(value);

    private bool Commit(string? value, TabsValueChangeReason reason, bool fromTrigger)
    {
        if (fromTrigger && State.IsDisabled)
        {
            return false;
        }

        if (value is not null && _disabled.Contains(value))
        {
            return false;
        }

        if (State.Value == value)
        {
            return false;
        }

        var details = new ChangeDetails<TabsValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(value, details);
        if (details.IsCanceled)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(Copy(State, value));
        return true;
    }

    private bool Enabled(string? value) => value is null || !_disabled.Contains(value);

    private static TabsState Copy(TabsState state, string? value) =>
        new()
        {
            Value = value,
            Orientation = state.Orientation,
            Activation = state.Activation,
            IsDisabled = state.IsDisabled,
        };
}

public sealed class TabsController
{
    private TabsControl? _control;

    public static TabsController Create() => new();

    public string? GetValue() => _control?.GetValue();

    public bool SetValue(string? value, TabsChangeOptions? options = null) =>
        _control?.SetValue(value, options) ?? false;

    public bool Select(string value, TabsChangeOptions? options = null) =>
        _control?.Select(value, options) ?? false;

    public void Focus() => _control?.Focus();

    internal void Attach(TabsControl control) => _control = control;

    internal void Detach(TabsControl control)
    {
        if (_control == control)
        {
            _control = null;
        }
    }
}
