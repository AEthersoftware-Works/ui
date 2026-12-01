using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class AccordionView : ComponentBase, IDisposable
{
    private readonly AccordionControl _control = new();
    private bool _valueSupplied;

    [Parameter]
    public IReadOnlyList<string> Value { get; set; } = [];

    [Parameter]
    public EventCallback<IReadOnlyList<string>> ValueChanged { get; set; }

    [Parameter]
    public IReadOnlyList<string> DefaultValue { get; set; } = [];

    [Parameter]
    public bool Multiple { get; set; }

    [Parameter]
    public bool Collapsible { get; set; } = true;

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<ChangeDetails<AccordionValueChangeReason>> OnValueChange { get; set; }

    [Parameter]
    public AccordionController? Controller { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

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
