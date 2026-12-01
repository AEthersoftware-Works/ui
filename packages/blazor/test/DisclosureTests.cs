using UiSdk.Core.Foundation.Disclosure;
using Xunit;

namespace UiSdk.Core.Tests;

public class DisclosureTests
{
    [Fact]
    public void Collapsible_trigger_respects_disabled_controller_does_not()
    {
        var control = new CollapsibleControl();
        control.Configure(false, false, false, true, null, null);

        Assert.False(control.Press());
        Assert.True(control.Open());
        Assert.True(control.IsOpen());
    }

    [Fact]
    public void Accordion_single_open_closes_the_other()
    {
        var control = new AccordionControl();
        control.Configure(false, null, ["a"], false, true, false, null);

        control.Toggle("b");

        Assert.Equal(["b"], control.GetValue());
    }

    [Fact]
    public void Accordion_keeps_one_open_when_not_collapsible()
    {
        var control = new AccordionControl();
        control.Configure(false, null, ["a"], false, false, false, null);

        Assert.False(control.Close("a"));
        Assert.True(control.IsOpen("a"));
    }

    [Fact]
    public void Tabs_manual_activation_moves_focus_without_selecting()
    {
        var control = new TabsControl();
        control.Configure(false, null, "one", TabsOrientation.Horizontal, TabsActivation.Manual, false, null);
        control.Register("one", false, () => { });
        control.Register("two", false, () => { });

        Assert.True(control.Move(1));
        Assert.Equal("one", control.GetValue());
    }

    [Fact]
    public void Tabs_automatic_activation_selects_the_next_tab()
    {
        var control = new TabsControl();
        control.Configure(false, null, "one", TabsOrientation.Horizontal, TabsActivation.Automatic, false, null);
        control.Register("one", false, () => { });
        control.Register("two", false, () => { });

        control.Move(1);

        Assert.Equal("two", control.GetValue());
    }
}
