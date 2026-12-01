using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Date;

public enum CalendarMode
{
    Single,
    Multiple,
    Range,
}

public enum CalendarValueChangeReason
{
    ItemPress,
    Imperative,
}

public sealed class CalendarControl
{
    private readonly Store<CalendarState> _store = new(new CalendarState());
    private bool _controlled;
    private bool _started;
    private DateOnly? _anchor;

    public CalendarState State => _store.Get();

    public void Configure(
        bool controlled,
        IReadOnlyList<DateOnly> value,
        IReadOnlyList<DateOnly> defaultValue,
        CalendarMode mode,
        DateOnly? month,
        DateOnly? min,
        DateOnly? max,
        bool deselectable,
        bool disabled,
        bool readOnly
    )
    {
        _controlled = controlled;
        var current = State;
        var next = controlled ? value : _started ? current.Value : defaultValue;
        var shown = month ?? (_started ? current.Month : next.FirstOrDefault(DateOnly.FromDateTime(DateTime.Today)));
        _started = true;
        _store.Set(
            new CalendarState
            {
                Value = Normalize(next, mode),
                Mode = mode,
                Month = new DateOnly(shown.Year, shown.Month, 1),
                Min = min,
                Max = max,
                Deselectable = deselectable,
                IsDisabled = disabled,
                IsReadOnly = readOnly,
            }
        );
    }

    public IReadOnlyList<DateOnly> GetValue() => State.Value;

    public bool IsSelected(DateOnly date) => State.Value.Contains(date);

    public bool IsUnavailable(DateOnly date) =>
        (State.Min is DateOnly min && date < min) || (State.Max is DateOnly max && date > max);

    public IReadOnlyList<DateOnly>? NextValue(DateOnly date)
    {
        if (State.IsDisabled || State.IsReadOnly || IsUnavailable(date))
        {
            return null;
        }

        var next = Next(date);
        return Same(State.Value, next) ? null : next;
    }

    public bool Press(DateOnly date)
    {
        var next = NextValue(date);
        if (next is null)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(Copy(State, next, new DateOnly(date.Year, date.Month, 1)));
        return true;
    }

    public void ShowMonth(DateOnly month) =>
        _store.Set(Copy(State, State.Value, new DateOnly(month.Year, month.Month, 1)));

    public void ShiftMonth(int delta) => ShowMonth(State.Month.AddMonths(delta));

    public IReadOnlyList<DateOnly> Days()
    {
        var first = State.Month;
        var start = first.AddDays(-(int)first.DayOfWeek);
        return Enumerable.Range(0, 42).Select(offset => start.AddDays(offset)).ToArray();
    }

    private IReadOnlyList<DateOnly> Next(DateOnly date)
    {
        if (State.Mode == CalendarMode.Multiple)
        {
            return State.Value.Contains(date)
                ? State.Value.Where(item => item != date).ToArray()
                : State.Value.Append(date).Order().ToArray();
        }

        if (State.Mode == CalendarMode.Range)
        {
            if (_anchor is null || State.Value.Count == 2)
            {
                _anchor = date;
                return [date];
            }

            var start = _anchor.Value <= date ? _anchor.Value : date;
            var end = _anchor.Value <= date ? date : _anchor.Value;
            _anchor = null;
            return [start, end];
        }

        if (State.Deselectable && State.Value.Count == 1 && State.Value[0] == date)
        {
            return [];
        }

        return [date];
    }

    private static IReadOnlyList<DateOnly> Normalize(IReadOnlyList<DateOnly> value, CalendarMode mode) =>
        mode == CalendarMode.Single ? value.Take(1).ToArray() : value.ToArray();

    private static bool Same(IReadOnlyList<DateOnly> left, IReadOnlyList<DateOnly> right) =>
        left.Count == right.Count && left.Zip(right).All(pair => pair.First == pair.Second);

    private static CalendarState Copy(CalendarState state, IReadOnlyList<DateOnly> value, DateOnly month) =>
        new()
        {
            Value = value,
            Mode = state.Mode,
            Month = month,
            Min = state.Min,
            Max = state.Max,
            Deselectable = state.Deselectable,
            IsDisabled = state.IsDisabled,
            IsReadOnly = state.IsReadOnly,
        };
}

public sealed class CalendarState
{
    public IReadOnlyList<DateOnly> Value { get; init; } = [];

    public CalendarMode Mode { get; init; }

    public DateOnly Month { get; init; }

    public DateOnly? Min { get; init; }

    public DateOnly? Max { get; init; }

    public bool Deselectable { get; init; }

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
