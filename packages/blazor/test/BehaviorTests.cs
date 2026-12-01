using UiSdk.Core.Foundation.Canvas;
using UiSdk.Core.Foundation.Focus;
using UiSdk.Core.Foundation.Forms;
using UiSdk.Core.Foundation.Lists;
using UiSdk.Core.Foundation.Motion;
using UiSdk.Core.Foundation.Number;
using UiSdk.Core.Foundation.Pointer;
using UiSdk.Core.Foundation.Popups;
using UiSdk.Core.Foundation.Preferences;
using UiSdk.Core.Foundation.Shortcuts;
using UiSdk.Core.Foundation.Storage;
using UiSdk.Core.Foundation.Text;
using Xunit;

namespace UiSdk.Core.Tests;

public class BehaviorTests
{
    [Fact]
    public void Roving_focus_flips_horizontal_arrows_in_right_to_left()
    {
        Assert.Equal(-1, RovingFocus.Step("ArrowRight", horizontal: true, rightToLeft: true));
        Assert.Equal(1, RovingFocus.Step("ArrowDown", horizontal: false, rightToLeft: true));
        Assert.Equal(0, RovingFocus.Index(0, 3, int.MinValue, loop: true));
    }

    [Fact]
    public void Form_association_disables_from_a_fieldset_and_keeps_a_controlled_reset()
    {
        Assert.True(FormAssociation.IsDisabled(false, true));
        Assert.True(FormAssociation.KeepsValueOnReset(true));
    }

    [Fact]
    public void Popup_dismiss_honors_dismissible()
    {
        Assert.False(PopupDismiss.AllowsEscape(false));
        Assert.True(PopupDismiss.AllowsOutsidePress(true));
    }

    [Fact]
    public void List_query_filters_and_typeahead_wraps()
    {
        Assert.Equal(["Apple"], ListQuery.Contains(["Apple", "Pear"], "app"));
        Assert.Equal("Pear", ListQuery.Typeahead(["Apple", "Pear"], "p", 0));
    }

    [Fact]
    public void Presence_stays_mounted_until_the_exit_finishes()
    {
        var presence = new Presence();
        presence.SetOpen(true, animate: true);
        presence.SetOpen(false, animate: true);

        Assert.True(presence.IsExiting);
        Assert.True(presence.IsMounted);
        presence.Finish();
        Assert.False(presence.IsMounted);
    }

    [Fact]
    public void Drag_session_reports_the_delta()
    {
        var drag = new DragSession();
        drag.Start(10, 4);

        Assert.Equal(7, drag.Move(13));
    }

    [Fact]
    public void Number_range_steps_from_the_minimum()
    {
        Assert.Equal(4, NumberRange.Step(3.6, 0, 2));
        Assert.Equal(10, NumberRange.Clamp(14, 0, 10));
    }

    [Fact]
    public void Text_value_refuses_a_read_only_commit()
    {
        Assert.Null(TextValue.Commit("next", readOnly: true, disabled: false));
        Assert.Equal("next", TextValue.Commit("next", false, false));
    }

    [Fact]
    public void Reduced_motion_skips_animation_and_escape_dismisses()
    {
        Assert.False(MotionPreference.ShouldAnimate(true));
        Assert.True(Shortcut.IsDismiss("Escape"));
        Assert.False(Shortcut.IsSubmit("Enter", shift: true));
    }

    [Fact]
    public void Memory_store_round_trips_and_canvas_hit_uses_the_box()
    {
        var store = new MemoryStore();
        store.Set("layout", "25,75");
        Assert.Equal("25,75", store.Get("layout"));
        Assert.True(CanvasHit.Contains(new Point(5, 5), 0, 0, 10, 10));
    }

    [Fact]
    public void Resizable_layout_round_trips_under_the_same_key_as_the_web_components()
    {
        var store = new MemoryStore();
        ResizableLayoutStore.Save(store, "board", ["a", "b"], [25, 75]);

        Assert.Contains("ui-sdk-resizable:board", store.Get("ui-sdk-resizable:board") is null ? "" : "ui-sdk-resizable:board");
        Assert.Equal([25d, 75d], ResizableLayoutStore.Load(store, "board", ["a", "b"]));
    }

    [Fact]
    public void Preference_ignores_a_saved_value_that_is_not_allowed()
    {
        var store = new MemoryStore();
        SavedValue.Write(store, "color-scheme", "blue");

        Assert.Equal("light", SavedValue.ReadAllowed(store, "color-scheme", ["light", "dark"], "light"));
    }
}
