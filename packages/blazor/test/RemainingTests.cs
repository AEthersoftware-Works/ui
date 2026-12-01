using UiSdk.Core.Foundation.Color;
using UiSdk.Core.Foundation.Date;
using UiSdk.Core.Foundation.Image;
using UiSdk.Core.Foundation.Selection;
using Xunit;

namespace UiSdk.Core.Tests;

public class RemainingTests
{
    [Fact]
    public void Calendar_single_replaces_the_date_and_range_needs_two_presses()
    {
        var calendar = new CalendarControl();
        var first = new DateOnly(2026, 5, 2);
        var second = new DateOnly(2026, 5, 9);
        calendar.Configure(false, [], [], CalendarMode.Single, first, null, null, false, false, false);
        calendar.Press(first);
        calendar.Press(second);
        Assert.Equal([second], calendar.GetValue());

        calendar.Configure(false, [], [], CalendarMode.Range, first, null, null, false, false, false);
        calendar.Press(first);
        calendar.Press(second);
        Assert.Equal([first, second], calendar.GetValue());
    }

    [Fact]
    public void Calendar_refuses_a_date_past_max()
    {
        var calendar = new CalendarControl();
        var day = new DateOnly(2026, 5, 20);
        calendar.Configure(false, [], [], CalendarMode.Single, day, null, new DateOnly(2026, 5, 10), false, false, false);

        Assert.False(calendar.Press(day));
    }

    [Fact]
    public void Date_input_arrow_changes_the_month_and_commits()
    {
        var input = new DateInputControl();
        input.Configure("2026-01-15");

        input.Step(1, 1);

        Assert.Equal("2026-02-15", input.Value);
    }

    [Fact]
    public void Carousel_loops_from_the_last_page()
    {
        var carousel = new CarouselControl();
        carousel.Configure(false, null, 3, 3, true);

        Assert.True(carousel.Next());
        Assert.Equal(1, carousel.GetPage());
    }

    [Fact]
    public void Resizable_nudge_keeps_the_minimum()
    {
        var group = new ResizableControl();
        group.Configure([20, 80], 2);

        Assert.False(group.Nudge(0, -15, 10));
        Assert.True(group.Nudge(0, 10, 10));
        Assert.Equal(30, group.Layout[0]);
    }

    [Fact]
    public void Crop_stays_inside_the_image()
    {
        var crop = new CropControl();
        crop.Configure(new CropRect { X = 0, Y = 0, Width = 20, Height = 20 }, 1, 100, 100);

        Assert.False(crop.Nudge(-5, 0, 100, 100));
    }

    [Fact]
    public void Color_expands_a_short_hex()
    {
        Assert.Equal("#112233", ColorValue.Normalize("#123"));
    }
}
