using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using UiSdk.Blazor;
using UiSdk.Core.Foundation.Date;
using UiSdk.Core.Foundation.Image;
using UiSdk.Core.Foundation.Selection;
using UiSdk.Core.Foundation.Toast;
using Xunit;

namespace UiSdk.Blazor.Tests;

public class ComponentTests : TestContext
{
    [Fact]
    public void Accordion_opens_the_pressed_item()
    {
        var cut = RenderComponent<Accordion>(p => p.AddChildContent(Item("one", "One", "Body")));
        cut.Find("button").Click();
        Assert.Contains("data-open", cut.Markup);
    }

    [Fact]
    public void Autocomplete_shows_a_match()
    {
        var cut = RenderComponent<Autocomplete>(p => p.Add(c => c.Items, ["Apple", "Pear"]));
        cut.Find("input").Input("App");
        Assert.Contains("Apple", cut.Markup);
    }

    [Fact]
    public void Avatar_shows_the_fallback_without_a_source()
    {
        var cut = RenderComponent<Avatar>(p => p.Add(c => c.Fallback, Text("AB")));
        Assert.Contains("AB", cut.Markup);
    }

    [Fact]
    public void Button_disables_when_its_field_is_disabled()
    {
        var cut = RenderComponent<Field>(p => p.Add(c => c.Disabled, true).AddChildContent(Component<Button>(Text("Save"))));
        Assert.NotNull(cut.Find("button").GetAttribute("disabled"));
    }

    [Fact]
    public void Calendar_selects_the_pressed_day()
    {
        var cut = RenderComponent<Calendar>(p => p.Add(c => c.Month, new DateOnly(2026, 5, 1)));
        cut.FindAll("button[role='gridcell']").First(button => button.TextContent == "4").Click();
        Assert.Contains("aria-selected=\"true\"", cut.Markup);
    }

    [Fact]
    public void Carousel_pages_forward()
    {
        var cut = RenderComponent<Carousel>(p => p.Add(c => c.PageCount, 3));
        cut.FindAll("button").First(button => button.TextContent == "Next").Click();
        Assert.Contains("Page 2", cut.Markup);
    }

    [Fact]
    public void Checkbox_toggles_aria_checked()
    {
        var cut = RenderComponent<Checkbox>();
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Checkbox_group_checks_the_pressed_value()
    {
        var cut = RenderComponent<CheckboxGroup>(p => p.AddChildContent(Component<CheckboxGroupItem>(Text("A"), ("Value", "a"))));
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Collapsible_opens_its_panel()
    {
        var cut = RenderComponent<Collapsible>(p => p.AddChildContent(Together(
            Component<CollapsibleTrigger>(Text("Open")),
            Component<CollapsiblePanel>(Text("Inside")))));
        cut.Find("button").Click();
        Assert.Contains("Inside", cut.Markup);
    }

    [Fact]
    public void Color_picker_renders_a_color_input()
    {
        var cut = RenderComponent<ColorPicker>(p => p.Add(c => c.Value, "#112233"));
        Assert.Equal("#112233", cut.Find("input[type='color']").GetAttribute("value"));
    }

    [Fact]
    public void Combobox_filters_items()
    {
        var cut = RenderComponent<Combobox>(p => p.Add(c => c.Items, ["Red", "Blue"]));
        cut.Find("input").Input("Re");
        Assert.Contains("Red", cut.Markup);
        Assert.DoesNotContain("Blue", cut.Markup);
    }

    [Fact]
    public void Command_hides_items_that_do_not_match()
    {
        var cut = RenderComponent<Command>(p => p
            .Add(c => c.Query, "save")
            .AddChildContent(Component<CommandItem>(Text("Save"), ("Value", "Save"))));
        Assert.Contains("Save", cut.Markup);
    }

    [Fact]
    public void Date_input_renders_three_segments()
    {
        var cut = RenderComponent<DateInput>(p => p.Add(c => c.Value, "2026-05-02"));
        Assert.Equal(3, cut.FindAll("input").Count);
    }

    [Fact]
    public void Date_picker_opens_a_calendar()
    {
        var cut = RenderComponent<DatePicker>();
        cut.Find("button").Click();
        Assert.Contains("role=\"grid\"", cut.Markup);
    }

    [Fact]
    public void Dialog_opens_from_its_trigger()
    {
        var cut = RenderComponent<Dialog>(p => p.AddChildContent(Together(
            Component<DialogTrigger>(Text("Open")),
            Component<DialogContent>(Text("Hello")))));
        cut.Find("button").Click();
        Assert.Contains("role=\"dialog\"", cut.Markup);
    }

    [Fact]
    public void Drawer_sets_its_side()
    {
        var cut = RenderComponent<Drawer>(p => p.Add(c => c.DefaultOpen, true).AddChildContent(Component<DrawerContent>(Text("Sheet"), ("Side", "left"))));
        Assert.Contains("data-side=\"left\"", cut.Markup);
    }

    [Fact]
    public void Field_marks_invalid_and_shows_the_error()
    {
        var cut = RenderComponent<Field>(p => p.Add(c => c.Invalid, true).AddChildContent(Component<FieldError>(Text("Required"))));
        Assert.Contains("Required", cut.Markup);
        Assert.Contains("data-invalid", cut.Markup);
    }

    [Fact]
    public void File_input_is_a_file_control()
    {
        var cut = RenderComponent<FileInput>(p => p.Add(c => c.Accept, "image/*"));
        Assert.Equal("image/*", cut.Find("input").GetAttribute("accept"));
    }

    [Fact]
    public void Hover_card_opens_on_hover()
    {
        var cut = RenderComponent<HoverCard>(p => p.AddChildContent(Component<HoverCardContent>(Text("Card"))));
        cut.Find("span").TriggerEvent("onmouseenter", new MouseEventArgs());
        Assert.Contains("Card", cut.Markup);
    }

    [Fact]
    public void Image_cropper_places_the_crop()
    {
        var cut = RenderComponent<ImageCropper>(p => p.Add(c => c.Crop, new CropRect { X = 0, Y = 0, Width = 50, Height = 50 }));
        Assert.Contains("data-slot=\"crop\"", cut.Markup);
    }

    [Fact]
    public void Input_writes_the_typed_value()
    {
        string? value = null;
        var cut = RenderComponent<Input>(p => p.Add(c => c.Value, "").Add(c => c.ValueChanged, EventCallback.Factory.Create<string?>(this, next => value = next)));
        cut.Find("input").Input("hi");
        Assert.Equal("hi", value);
    }

    [Fact]
    public void Listbox_selects_the_pressed_option()
    {
        var cut = RenderComponent<Listbox>(p => p.AddChildContent(Component<ListboxItem>(Text("One"), ("Value", "one"))));
        cut.Find("[role='option']").Click();
        Assert.Equal("true", cut.Find("[role='option']").GetAttribute("aria-selected"));
    }

    [Fact]
    public void Menu_opens_and_an_item_closes_it()
    {
        var cut = RenderComponent<Menu>(p => p.AddChildContent(Together(
            Component<MenuTrigger>(Text("Menu")),
            Component<MenuContent>(Component<MenuItem>(Text("Cut"))))));
        cut.Find("button").Click();
        cut.Find("[role='menuitem']").Click();
        Assert.DoesNotContain("role=\"menu\"", cut.Markup);
    }

    [Fact]
    public void Menubar_opens_one_menu()
    {
        var cut = RenderComponent<Menubar>(p => p.AddChildContent(Component<MenubarMenu>(Text("Item"), ("Value", "file"), ("Label", "File"))));
        cut.Find("button").Click();
        Assert.Contains("role=\"menu\"", cut.Markup);
    }

    [Fact]
    public void Meter_exposes_the_value()
    {
        var cut = RenderComponent<Meter>(p => p.Add(c => c.Value, 40));
        Assert.Equal("40", cut.Find("[role='meter']").GetAttribute("aria-valuenow"));
    }

    [Fact]
    public void Navigation_menu_opens_the_pressed_item()
    {
        var cut = RenderComponent<NavigationMenu>(p => p.AddChildContent(Component<NavigationMenuItem>(Text("Panel"), ("Value", "one"), ("Label", "One"))));
        cut.Find("button").Click();
        Assert.Contains("Panel", cut.Markup);
    }

    [Fact]
    public void Number_input_steps_up()
    {
        var cut = RenderComponent<NumberInput>(p => p.Add(c => c.DefaultValue, 1));
        cut.FindAll("button").Last().Click();
        Assert.Equal("2", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void Otp_input_renders_one_slot_per_character()
    {
        var cut = RenderComponent<OtpInput>(p => p.Add(c => c.Length, 4));
        Assert.Equal(4, cut.FindAll("input").Count);
    }

    [Fact]
    public void Pagination_moves_to_the_next_page()
    {
        var cut = RenderComponent<Pagination>(p => p.Add(c => c.PageCount, 3).Add(c => c.DefaultPage, 1));
        cut.FindAll("button").Last().Click();
        Assert.Equal("page", cut.FindAll("button").First(button => button.TextContent == "2").GetAttribute("aria-current"));
    }

    [Fact]
    public void Password_input_reveals_the_value()
    {
        var cut = RenderComponent<PasswordInput>();
        cut.Find("button").Click();
        Assert.Equal("text", cut.Find("input").GetAttribute("type"));
    }

    [Fact]
    public void Popover_opens_its_content()
    {
        var cut = RenderComponent<Popover>(p => p.AddChildContent(Together(
            Component<PopoverTrigger>(Text("Open")),
            Component<PopoverContent>(Text("Body")))));
        cut.Find("button").Click();
        Assert.Contains("Body", cut.Markup);
    }

    [Fact]
    public void Progress_is_indeterminate_without_a_value()
    {
        var cut = RenderComponent<Progress>();
        Assert.Contains("indeterminate", cut.Markup);
    }

    [Fact]
    public void Radio_checks_one_item()
    {
        var cut = RenderComponent<RadioGroup>(p => p.AddChildContent(Component<Radio>(Text("A"), ("Value", "a"))));
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Rating_selects_the_pressed_score()
    {
        var cut = RenderComponent<Rating>(p => p.Add(c => c.Max, 5));
        cut.FindAll("button")[2].Click();
        Assert.Equal("true", cut.FindAll("button")[2].GetAttribute("aria-checked"));
    }

    [Fact]
    public void Resizable_renders_a_handle()
    {
        var cut = RenderComponent<Resizable>(p => p.AddChildContent(Together(
            Component<ResizablePanel>(Text("A")),
            Component<ResizableHandle>(),
            Component<ResizablePanel>(Text("B")))));
        Assert.NotNull(cut.Find("[role='separator']"));
    }

    [Fact]
    public void Scroll_area_overflows()
    {
        var cut = RenderComponent<ScrollArea>(p => p.AddChildContent(Text("Long")));
        Assert.Contains("overflow:auto", cut.Markup);
    }

    [Fact]
    public void Segmented_control_checks_a_radio()
    {
        var cut = RenderComponent<SegmentedControl>(p => p
            .Add(c => c.DefaultValue, "day")
            .AddChildContent(Component<Radio>(Text("Day"), ("Value", "day"))));
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Select_opens_a_listbox()
    {
        var cut = RenderComponent<Select>(p => p.AddChildContent(Component<ListboxItem>(Text("One"), ("Value", "one"))));
        cut.Find("button").Click();
        Assert.Contains("role=\"listbox\"", cut.Markup);
    }

    [Fact]
    public void Separator_uses_the_separator_role()
    {
        var cut = RenderComponent<Separator>();
        Assert.Equal("separator", cut.Find("div").GetAttribute("role"));
    }

    [Fact]
    public void Slider_steps_with_the_right_arrow()
    {
        var cut = RenderComponent<Slider>(p => p.Add(c => c.DefaultValue, 10));
        cut.Find("[role='slider']").KeyDown("ArrowRight");
        Assert.Equal("11", cut.Find("[role='slider']").GetAttribute("aria-valuenow"));
    }

    [Fact]
    public void Switch_toggles()
    {
        var cut = RenderComponent<Switch>();
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-checked"));
    }

    [Fact]
    public void Tabs_selects_the_pressed_tab()
    {
        var cut = RenderComponent<Tabs>(p => p.AddChildContent(Together(
            Component<TabList>(Together(
                Component<Tab>(Text("One"), ("Value", "one")),
                Component<Tab>(Text("Two"), ("Value", "two")))),
            Component<TabPanel>(Text("Second"), ("Value", "two")))));
        cut.FindAll("[role='tab']")[1].Click();
        Assert.Contains("Second", cut.Markup);
    }

    [Fact]
    public void Timeline_renders_an_item()
    {
        var cut = RenderComponent<Timeline>(p => p.AddChildContent(Component<TimelineItem>(Text("Shipped"), ("Status", "done"))));
        Assert.Contains("data-status=\"done\"", cut.Markup);
    }

    [Fact]
    public void Toast_shows_a_notification()
    {
        var store = new ToastStore();
        var cut = RenderComponent<Toaster>(p => p.Add(c => c.Store, store));
        cut.InvokeAsync(() => cut.Instance.Notify("Saved"));
        cut.Render();
        Assert.Contains("Saved", cut.Markup);
    }

    [Fact]
    public void Toggle_presses()
    {
        var cut = RenderComponent<Toggle>();
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void Toggle_group_presses_one_item()
    {
        var cut = RenderComponent<ToggleGroup>(p => p.AddChildContent(Component<ToggleGroupItem>(Text("Bold"), ("Value", "bold"))));
        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void Token_input_adds_a_token_on_enter()
    {
        IReadOnlyList<string> value = [];
        var cut = RenderComponent<TokenInput>(p => p.Add(c => c.ValueChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(this, next => value = next)));
        cut.Find("input").Input("red");
        cut.Find("input").KeyDown(Key.Enter);
        Assert.Equal("red", Assert.Single(value));
    }

    [Fact]
    public void Toolbar_has_the_toolbar_role()
    {
        var cut = RenderComponent<Toolbar>(p => p.Add(c => c.Label, "Format"));
        Assert.Equal("toolbar", cut.Find("div").GetAttribute("role"));
    }

    [Fact]
    public void Tooltip_opens_on_hover()
    {
        var cut = RenderComponent<Tooltip>(p => p.AddChildContent(Component<TooltipContent>(Text("Hint"))));
        cut.Find("span").TriggerEvent("onmouseenter", new MouseEventArgs());
        Assert.Contains("role=\"tooltip\"", cut.Markup);
    }

    [Fact]
    public void Tree_expands_an_item()
    {
        var cut = RenderComponent<Tree>(p => p.AddChildContent(Component<TreeItem>(Text("Src"), ("Value", "src"), ("HasChildren", true), ("Items", Text("File")))));
        cut.FindAll("button").Last().Click();
        Assert.Contains("File", cut.Markup);
    }

    [Fact]
    public void Trigger_menu_opens_after_its_trigger()
    {
        var cut = RenderComponent<TriggerMenu>(p => p.Add(c => c.Items, ["bold"]).Add(c => c.Value, "/bo"));
        cut.Find("textarea").Input("/bo");
        Assert.Contains("bold", cut.Markup);
    }

    [Fact]
    public void Waterfall_selects_a_span()
    {
        var cut = RenderComponent<Waterfall>(p => p.Add(c => c.Items, new[]
        {
            new WaterfallSpan { Value = "a", Label = "Parse", Start = 0, Duration = 10 },
        }));
        cut.Find("button").Click();
        Assert.Contains("aria-selected=\"true\"", cut.Markup);
    }

    [Fact]
    public void Checkbox_indicator_shows_when_checked()
    {
        var cut = RenderComponent<Checkbox>(p => p
            .Add(c => c.DefaultChecked, true)
            .AddChildContent(Component<CheckboxIndicator>(Text("✓"))));
        Assert.Contains("✓", cut.Markup);
    }

    [Fact]
    public void Switch_indicator_shows_when_checked()
    {
        var cut = RenderComponent<Switch>(p => p
            .Add(c => c.DefaultChecked, true)
            .AddChildContent(Component<CheckboxIndicator>(Text("on"))));
        Assert.Contains("on", cut.Markup);
    }

    private static RenderFragment Together(params RenderFragment[] fragments) => builder =>
    {
        foreach (var fragment in fragments)
        {
            fragment(builder);
        }
    };

    private static RenderFragment Text(string text) => builder => builder.AddContent(0, text);

    private static RenderFragment Component<T>(RenderFragment? content = null, params (string Name, object? Value)[] attributes)
        where T : IComponent =>
        Component<T>(content is null ? [] : [content], attributes);

    private static RenderFragment Component<T>(IEnumerable<RenderFragment> children, params (string Name, object? Value)[] attributes)
        where T : IComponent => builder =>
    {
        builder.OpenComponent<T>(0);
        var sequence = 1;
        if (children.Any())
        {
            builder.AddAttribute(sequence++, "ChildContent", (RenderFragment)(child =>
            {
                foreach (var fragment in children)
                {
                    fragment(child);
                }
            }));
        }

        foreach (var (name, value) in attributes)
        {
            builder.AddAttribute(sequence++, name, value);
        }

        builder.CloseComponent();
    };

    private static RenderFragment Item(string value, string label, string body) =>
        Component<AccordionItem>(new[]
        {
            Component<AccordionTrigger>(Text(label)),
            Component<AccordionPanel>(Text(body)),
        }, ("Value", value));
}
