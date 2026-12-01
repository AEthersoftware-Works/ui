using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;
using UiSdk.Core.Foundation.Forms;
using UiSdk.Core.Foundation.Kernel;
using Xunit;

namespace UiSdk.Core.Tests;

public class KernelTests
{
    [Fact]
    public void Part_names_match_the_kernel_rule()
    {
        Assert.Equal("checkbox", PartNames.For("checkbox"));
        Assert.Equal("checkbox", PartNames.For("checkbox", "root"));
        Assert.Equal("checkbox-indicator", PartNames.For("checkbox", "indicator"));
    }

    [Fact]
    public void Follow_is_what_get_returns_until_a_write_lands()
    {
        var store = new Store<ToggleState>(new ToggleState());
        store.Follow(held => new ToggleState { Checked = CheckedState.Checked, Initial = held.Initial });

        Assert.Equal(CheckedState.Checked, store.Get().Checked);
        Assert.Equal(CheckedState.Unchecked, store.Held().Checked);
    }

    [Fact]
    public void View_hides_held_state_for_the_read()
    {
        var store = new Store<ToggleState>(new ToggleState { Checked = CheckedState.Checked });
        var seen = store.View(new ToggleState(), () => store.Get().Checked);

        Assert.Equal(CheckedState.Unchecked, seen);
        Assert.Equal(CheckedState.Checked, store.Get().Checked);
    }

    [Fact]
    public void Checkbox_and_collapsible_share_the_controller_host()
    {
        var checkbox = CheckboxController.Create();
        var collapsible = CollapsibleController.Create();

        Assert.False(checkbox.Toggle());
        Assert.False(collapsible.Toggle());

        var toggle = new ToggleControl(true);
        toggle.Configure(false, default, default, false, false, false, null, "on", null, null);
        checkbox.Attach(toggle);
        Assert.True(checkbox.Toggle());
        checkbox.Detach(toggle);
        Assert.False(checkbox.Toggle());

        var panel = new CollapsibleControl();
        panel.Configure(false, false, false, false, null, null);
        collapsible.Attach(panel);
        Assert.True(collapsible.Open());
        Assert.True(collapsible.IsOpen());
    }

    [Fact]
    public void Change_details_carry_a_source()
    {
        var details = new ChangeDetails<string>
        {
            Reason = "press",
            Source = ChangeSource.Keyboard,
        };

        Assert.Equal(ChangeSource.Keyboard, details.Source);
        details.Cancel();
        Assert.True(details.IsCanceled);
    }
}
