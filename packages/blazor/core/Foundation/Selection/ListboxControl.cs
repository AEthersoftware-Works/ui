using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum ListboxValueChangeReason
{
    ItemPress,
    ListNavigation,
    Imperative,
}

public delegate void ListboxValueChangeHandler(
    IReadOnlyList<string> value,
    ChangeDetails<ListboxValueChangeReason> details
);

public sealed class ListboxControl
{
    private readonly Store<ListboxState> _store = new(new ListboxState());
    private readonly List<string> _order = [];
    private readonly HashSet<string> _disabled = [];
    private ListboxValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public ListboxState State => _store.Get();

    public IReadOnlyList<string> Order => _order;

    public void Configure(
        bool controlled,
        IReadOnlyList<string>? value,
        IReadOnlyList<string>? defaultValue,
        bool multiple,
        bool disabled,
        ListboxValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = controlled ? value ?? [] : _started ? current.Value : defaultValue ?? [];
        _started = true;
        _store.Set(
            new ListboxState
            {
                Value = multiple ? next.Distinct().ToArray() : next.Take(1).ToArray(),
                Multiple = multiple,
                IsDisabled = disabled,
                Highlighted = current.Highlighted,
            }
        );
    }

    public IReadOnlyList<string> GetValue() => State.Value;

    public bool IsSelected(string value) => State.Value.Contains(value);

    public void Register(string value, bool disabled)
    {
        if (!_order.Contains(value))
        {
            _order.Add(value);
        }

        if (disabled)
        {
            _disabled.Add(value);
        }
        else
        {
            _disabled.Remove(value);
        }
    }

    public void Unregister(string value)
    {
        _order.Remove(value);
        _disabled.Remove(value);
    }

    public bool Press(string value) => Select(value, ListboxValueChangeReason.ItemPress);

    public bool Move(int step)
    {
        if (_order.Count == 0)
        {
            return false;
        }

        var start = _order.IndexOf(State.Highlighted ?? State.Value.FirstOrDefault() ?? "");
        if (start < 0)
        {
            start = 0;
        }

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

            Highlight(value);
            return State.Multiple || Select(value, ListboxValueChangeReason.ListNavigation);
        }

        return false;
    }

    public void Highlight(string value) =>
        _store.Set(
            new ListboxState
            {
                Value = State.Value,
                Multiple = State.Multiple,
                IsDisabled = State.IsDisabled,
                Highlighted = value,
            }
        );

    private bool Select(string value, ListboxValueChangeReason reason)
    {
        if (State.IsDisabled || _disabled.Contains(value))
        {
            return false;
        }

        IReadOnlyList<string> next = State.Multiple
            ? State.Value.Contains(value)
                ? State.Value.Where(item => item != value).ToArray()
                : State.Value.Append(value).ToArray()
            : [value];
        if (!State.Multiple && State.Value.Count == 1 && State.Value[0] == value)
        {
            Highlight(value);
            return false;
        }

        var details = new ChangeDetails<ListboxValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(next, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(
            new ListboxState
            {
                Value = next,
                Multiple = State.Multiple,
                IsDisabled = State.IsDisabled,
                Highlighted = value,
            }
        );
        return true;
    }
}

public sealed class ListboxState
{
    public IReadOnlyList<string> Value { get; init; } = [];

    public bool Multiple { get; init; }

    public bool IsDisabled { get; init; }

    public string? Highlighted { get; init; }
}
