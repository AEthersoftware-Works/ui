using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Forms;

public enum NumberInputValueChangeReason
{
    Typing,
    Step,
    Imperative,
}

public delegate void NumberInputValueChangeHandler(
    double? value,
    ChangeDetails<NumberInputValueChangeReason> details
);

public sealed class NumberInputControl
{
    private readonly Store<NumberInputState> _store = new(new NumberInputState());
    private NumberInputValueChangeHandler? _onValueChange;
    private bool _controlled;
    private bool _started;

    public NumberInputState State => _store.Get();

    public void Configure(
        bool controlled,
        double? value,
        double? defaultValue,
        double? min,
        double? max,
        double step,
        bool disabled,
        bool readOnly,
        NumberInputValueChangeHandler? onValueChange
    )
    {
        _controlled = controlled;
        _onValueChange = onValueChange;
        var current = State;
        var next = controlled ? value : _started ? current.Value : defaultValue;
        _started = true;
        _store.Set(
            new NumberInputState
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

    public double? GetValue() => State.Value;

    public bool SetValue(double? value, NumberInputValueChangeReason reason) =>
        Commit(value, reason, fromUser: reason != NumberInputValueChangeReason.Imperative);

    public bool StepBy(int direction) =>
        Commit((State.Value ?? State.Min ?? 0) + direction * State.Step, NumberInputValueChangeReason.Step, fromUser: true);

    public bool CommitText(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return SetValue(null, NumberInputValueChangeReason.Typing);
        }

        return double.TryParse(text, out var parsed)
            && SetValue(Clamp(parsed), NumberInputValueChangeReason.Typing);
    }

    private bool Commit(double? value, NumberInputValueChangeReason reason, bool fromUser)
    {
        var state = State;
        if (fromUser && (state.IsDisabled || state.IsReadOnly))
        {
            return false;
        }

        double? next = value is null ? null : Clamp(value.Value);
        if (state.Value == next)
        {
            return false;
        }

        var details = new ChangeDetails<NumberInputValueChangeReason> { Reason = reason };
        _onValueChange?.Invoke(next, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(
            new NumberInputState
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

    private double Clamp(double value)
    {
        if (State.Min is double min && value < min)
        {
            value = min;
        }

        if (State.Max is double max && value > max)
        {
            value = max;
        }

        return value;
    }
}

public sealed class NumberInputState
{
    public double? Value { get; init; }

    public double? Min { get; init; }

    public double? Max { get; init; }

    public double Step { get; init; } = 1;

    public bool IsDisabled { get; init; }

    public bool IsReadOnly { get; init; }
}
