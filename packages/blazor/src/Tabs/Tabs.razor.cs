using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class TabsView : ComponentBase, IDisposable
{
    private readonly TabsControl _control = new();
    private bool _valueSupplied;

    [Parameter]
    public string? Value { get; set; }

    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    [Parameter]
    public string? DefaultValue { get; set; }

    [Parameter]
    public TabsOrientation Orientation { get; set; } = TabsOrientation.Horizontal;

    [Parameter]
    public TabsActivation Activation { get; set; } = TabsActivation.Automatic;

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<ChangeDetails<TabsValueChangeReason>> OnValueChange { get; set; }

    [Parameter]
    public TabsController? Controller { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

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
