using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum SliderValueChangeReason
{
    Keyboard,
    Pointer,
    Imperative,
}

public sealed class SliderChangeOptions
{
    public SliderValueChangeReason Reason { get; init; } = SliderValueChangeReason.Imperative;
}

public delegate void SliderValueChangeHandler(
    double value,
    ChangeDetails<SliderValueChangeReason> details
);

public sealed class SliderControl
{
    private readonly Store<SliderState> _store = new(new SliderState());
    private SliderValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public SliderState State => _store.Get();

    public void Configure(
        bool controlled,
        double? value,
        double? defaultValue,
        double min,
        double max,
        double step,
        bool disabled,
        bool readOnly,
        SliderValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var start = Clamp(defaultValue ?? min, min, max, step);
        var next = controlled
            ? Clamp(value ?? min, min, max, step)
            : _started
                ? Clamp(current.Value, min, max, step)
                : start;
        _started = true;
        _store.Set(
            new SliderState
            {
                Value = next,
                Min = min,
                Max = max,
                Step = step <= 0 ? 1 : step,
                IsDisabled = disabled,
                IsReadOnly = readOnly,
            }
        );
    }

    public double GetValue() => State.Value;

    public double Percent =>
        State.Max <= State.Min ? 0 : (State.Value - State.Min) / (State.Max - State.Min) * 100;

    public bool SetValue(double value, SliderChangeOptions? options = null) =>
        Commit(value, options?.Reason ?? SliderValueChangeReason.Imperative, fromUser: false);

    public bool StepBy(int direction) =>
        Commit(State.Value + direction * State.Step, SliderValueChangeReason.Keyboard, fromUser: true);

    private bool Commit(double value, SliderValueChangeReason reason, bool fromUser)
    {
        var state = State;
        if (fromUser && (state.IsDisabled || state.IsReadOnly))
        {
            return false;
        }

        var next = Clamp(value, state.Min, state.Max, state.Step);
        if (next == state.Value)
        {
            return false;
        }

        var details = new ChangeDetails<SliderValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(next, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(
            new SliderState
            {
                Value = next,
                Min = state.Min,
                Max = state.Max,
                Step = state.Step,
                IsDisabled = state.IsDisabled,
                IsReadOnly = state.IsReadOnly,
            }
        );
        return true;
    }

    public static double Clamp(double value, double min, double max, double step)
    {
        if (max < min)
        {
            (min, max) = (max, min);
        }

        var stepped = UiSdk.Core.Foundation.Number.NumberRange.Step(value, min, step);
        return UiSdk.Core.Foundation.Number.NumberRange.Clamp(stepped, min, max);
    }
}

public sealed class SliderState
{
    public double Value { get; init; }

    public double Min { get; init; }

    public double Max { get; init; } = 100;

    public double Step { get; init; } = 1;

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
