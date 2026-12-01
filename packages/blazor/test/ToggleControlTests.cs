using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Forms;
using Xunit;

namespace UiSdk.Core.Tests;

public class ToggleControlTests
{
    [Fact]
    public void Toggle_flips_uncontrolled_checkbox()
    {
        var control = new ToggleControl(allowIndeterminate: true);
        control.Configure(defaultChecked: false);

        Assert.True(control.Toggle(new CheckboxChangeOptions { Reason = CheckboxChangeReason.Press }));
        Assert.Equal(CheckedState.Checked, control.GetChecked());
    }

    [Fact]
    public void Disabled_ignores_toggle()
    {
        var control = new ToggleControl(allowIndeterminate: true);
        control.Configure(disabled: true);

        Assert.False(control.Toggle());
        Assert.Equal(CheckedState.Unchecked, control.GetChecked());
    }

    [Fact]
    public void Cancel_stops_the_change()
    {
        var control = new ToggleControl(allowIndeterminate: true);
        control.Configure(onCheckedChange: (_, details) => details.Cancel());

        Assert.False(control.Toggle());
        Assert.Equal(CheckedState.Unchecked, control.GetChecked());
    }

    [Fact]
    public void Indeterminate_press_becomes_checked()
    {
        var control = new ToggleControl(allowIndeterminate: true);
        control.Configure(defaultChecked: CheckedState.Indeterminate);

        control.Toggle();

        Assert.Equal(CheckedState.Checked, control.GetChecked());
    }

    [Fact]
    public void Switch_rejects_indeterminate()
    {
        var control = new ToggleControl(allowIndeterminate: false);
        control.Configure(defaultChecked: CheckedState.Indeterminate);

        Assert.Equal(CheckedState.Checked, control.GetChecked());
    }

    [Fact]
    public void Controller_does_nothing_before_attach()
    {
        var controller = CheckboxController.Create();

        Assert.False(controller.Toggle());
        Assert.Equal(CheckedState.Unchecked, controller.GetChecked());
    }

}

file static class ToggleConfigure
{
    public static void Configure(
        this ToggleControl control,
        CheckedState defaultChecked = default,
        bool disabled = false,
        CheckedChangeHandler? onCheckedChange = null
    ) =>
        control.Configure(
            controlled: false,
            controlledValue: default,
            defaultChecked,
            disabled,
            readOnly: false,
            required: false,
            name: null,
            value: "on",
            onCheckedChange,
            focus: null
        );
}
