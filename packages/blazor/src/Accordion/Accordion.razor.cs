using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class AccordionView : ComponentBase, IDisposable
{
    private readonly AccordionControl _control = new();
    private bool _valueSupplied;

    /// <summary>The selected value. Pass it to control the component.</summary>
    [Parameter]
    public IReadOnlyList<string> Value { get; set; } = [];

    /// <summary>Runs when the value wants to change. Pair it with Value for @bind-Value.</summary>
    [Parameter]
    public EventCallback<IReadOnlyList<string>> ValueChanged { get; set; }

    /// <summary>The value at first, when uncontrolled.</summary>
    [Parameter]
    public IReadOnlyList<string> DefaultValue { get; set; } = [];

    /// <summary>Whether several items can be selected or open at once.</summary>
    [Parameter]
    public bool Multiple { get; set; }

    /// <summary>Whether the open item can close when only one may be open.</summary>
    [Parameter]
    public bool Collapsible { get; set; } = true;

    /// <summary>Stops changes. A trigger stays focusable where the pattern asks.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Runs when the value wants to change. details.Reason says why, and details.Cancel() stops it.</summary>
    [Parameter]
    public EventCallback<ChangeDetails<AccordionValueChangeReason>> OnValueChange { get; set; }

    /// <summary>Drives it from anywhere. Create one with the matching Create method.</summary>
    [Parameter]
    public AccordionController? Controller { get; set; }

    /// <summary>The content inside this part.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Attributes written on this part's element, after its own.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    internal AccordionControl Control => _control;

    public Task Refresh() => InvokeAsync(StateHasChanged);

    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<IReadOnlyList<string>>(nameof(Value), out var value))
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
            Multiple,
            Collapsible,
            Disabled,
            OnChange
        );
    }

    public void Dispose()
    {
        Controller?.Detach(_control);
        GC.SuppressFinalize(this);
    }

    private void OnChange(IReadOnlyList<string> value, ChangeDetails<AccordionValueChangeReason> details)
    {
        _ = OnValueChange.InvokeAsync(details);
        if (!details.IsCanceled && ValueChanged.HasDelegate)
        {
            _ = ValueChanged.InvokeAsync(value);
        }
    }
}
