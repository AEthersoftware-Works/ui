using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Forms;

public sealed class CheckboxController
{
    private ToggleControl? _control;
    private bool _hasAttached;

    public static CheckboxController Create() => new();

    public CheckedState GetChecked() => _control?.GetChecked() ?? CheckedState.Unchecked;

    public bool SetChecked(CheckedState checkedState, CheckboxChangeOptions? options = null) =>
        _control?.SetChecked(checkedState, options) ?? Warn(nameof(SetChecked));

    public bool Toggle(CheckboxChangeOptions? options = null) =>
        _control?.Toggle(options) ?? Warn(nameof(Toggle));

    public void Focus()
    {
        if (_control is null)
        {
            Warn(nameof(Focus));
            return;
        }

        _control.Focus();
    }

    internal void Attach(ToggleControl control)
    {
        _control = control;
        _hasAttached = true;
    }

    internal void Detach(ToggleControl control)
    {
        if (_control == control)
        {
            _control = null;
        }
    }

    private bool Warn(string name)
    {
        if (!_hasAttached)
        {
            Console.Error.WriteLine(
                $"{name}() was called before its component attached and did nothing."
            );
        }

        return false;
    }
}

public sealed class SwitchController
{
    private readonly CheckboxController _inner = new();

    public static SwitchController Create() => new();

    public bool GetChecked() => _inner.GetChecked() == CheckedState.Checked;

    public bool SetChecked(bool checkedState, CheckboxChangeOptions? options = null) =>
        _inner.SetChecked(checkedState, options);

    public bool Toggle(CheckboxChangeOptions? options = null) => _inner.Toggle(options);

    public void Focus() => _inner.Focus();

    internal void Attach(ToggleControl control) => _inner.Attach(control);

    internal void Detach(ToggleControl control) => _inner.Detach(control);
}

