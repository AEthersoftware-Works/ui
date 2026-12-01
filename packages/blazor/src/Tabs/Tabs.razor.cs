using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class TabsView : ComponentBase, IDisposable
{
    private readonly TabsControl _control = new();
    private bool _valueSupplied;

    /// <summary>The selected value. Pass it to control the component.</summary>
    [Parameter]
    public string? Value { get; set; }

    /// <summary>Runs when the value wants to change. Pair it with Value for @bind-Value.</summary>
    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    /// <summary>The value at first, when uncontrolled.</summary>
    [Parameter]
    public string? DefaultValue { get; set; }

    /// <summary>Which way it runs, which picks the arrow keys that move.</summary>
    [Parameter]
    public TabsOrientation Orientation { get; set; } = TabsOrientation.Horizontal;

    /// <summary>Whether arrow keys select a tab, or only move focus.</summary>
    [Parameter]
    public TabsActivation Activation { get; set; } = TabsActivation.Automatic;

    /// <summary>Stops changes. A trigger stays focusable where the pattern asks.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Runs when the value wants to change. details.Reason says why, and details.Cancel() stops it.</summary>
    [Parameter]
    public EventCallback<ChangeDetails<TabsValueChangeReason>> OnValueChange { get; set; }

    /// <summary>Drives it from anywhere. Create one with the matching Create method.</summary>
    [Parameter]
    public TabsController? Controller { get; set; }

    /// <summary>The content inside this part.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Attributes written on this part's element, after its own.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    internal TabsControl Control => _control;

    public Task Refresh() => InvokeAsync(StateHasChanged);

    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<string?>(nameof(Value), out var value))
        {
            _valueSupplied = true;
            Value = value;
        }

        return base.SetParametersAsync(parameters);
    }

    protected override void OnInitialized() => Controller?.Attach(_control);

    protected override void OnParametersSet()
    {
        _control.Configure(
            _valueSupplied || ValueChanged.HasDelegate,
            Value,
            DefaultValue,
            Orientation,
            Activation,
            Disabled,
            OnChange
        );
    }

    public void Dispose()
    {
        Controller?.Detach(_control);
        GC.SuppressFinalize(this);
    }

    private void OnChange(string? value, ChangeDetails<TabsValueChangeReason> details)
    {
        _ = OnValueChange.InvokeAsync(details);
        if (!details.IsCanceled && ValueChanged.HasDelegate)
        {
            _ = ValueChanged.InvokeAsync(value);
        }
    }
}
