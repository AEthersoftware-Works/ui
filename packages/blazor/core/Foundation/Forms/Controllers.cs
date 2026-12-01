using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Kernel;

namespace UiSdk.Core.Foundation.Forms;

public sealed class CheckboxController
{
    private readonly ControllerHost<ToggleControl> _host = new();

    public static CheckboxController Create() => new();

    public CheckedState GetChecked() => _host.Current?.GetChecked() ?? CheckedState.Unchecked;

    public bool SetChecked(CheckedState checkedState, CheckboxChangeOptions? options = null) =>
        _host.Call(nameof(SetChecked), control => control.SetChecked(checkedState, options), false);

    public bool Toggle(CheckboxChangeOptions? options = null) =>
        _host.Call(nameof(Toggle), control => control.Toggle(options), false);

    public void Focus() => _host.Call(nameof(Focus), control => control.Focus());

    internal void Attach(ToggleControl control) => _host.Attach(control);

    internal void Detach(ToggleControl control) => _host.Detach(control);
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

