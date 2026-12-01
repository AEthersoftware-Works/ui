using UiSdk.Core.Foundation.Forms;
using UiSdk.Core.Foundation.Gauge;
using UiSdk.Core.Foundation.Selection;
using Xunit;

namespace UiSdk.Core.Tests;

public class SelectionTests
{
    [Fact]
    public void Radio_checks_one_value()
    {
        var group = new RadioGroupControl();
        group.Configure(false, null, "a", false, false, null);

        group.Press("b");

        Assert.Equal("b", group.GetValue());
        Assert.False(group.IsChecked("a"));
    }

    [Fact]
    public void Toggle_group_single_replaces_the_pressed_item()
    {
        var group = new ToggleGroupControl();
        group.Configure(false, null, ["a"], false, false, null);

        group.Toggle("b");

        Assert.Equal(new[] { "b" }, group.GetValue());
    }

    [Fact]
    public void Slider_steps_and_clamps()
    {
        var slider = new SliderControl();
        slider.Configure(false, null, 0, 0, 10, 2, false, false, null);

        slider.StepBy(1);
        slider.StepBy(20);

        Assert.Equal(10, slider.GetValue());
    }

    [Fact]
    public void Checkbox_group_toggles_membership()
    {
        var group = new CheckboxGroupControl();
        group.Configure(false, null, ["a"], false, false, null);

        group.Toggle("b");
        group.Toggle("a");

        Assert.Equal(new[] { "b" }, group.GetValue());
    }

    [Fact]
    public void Rating_press_again_clears()
    {
        var rating = new RatingControl();
        rating.Configure(false, null, 2, 5, false, false, null);

        rating.Press(2);

        Assert.Null(rating.GetValue());
    }

    [Fact]
    public void Gauge_percent_clamps()
    {
        Assert.Equal(100, GaugeMath.Percent(150, 0, 100));
        Assert.Equal(ProgressStatus.Indeterminate, GaugeMath.Status(null, 0, 100));
        Assert.Equal(ProgressStatus.Done, GaugeMath.Status(100, 0, 100));
    }
}
