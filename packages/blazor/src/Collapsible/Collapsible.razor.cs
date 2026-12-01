using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class CollapsibleView : ComponentBase, IDisposable
{
    private readonly CollapsibleControl _control = new();
    private bool _openSupplied;
    private ElementReference _trigger;

    [Parameter]
    public bool Open { get; set; }

    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    [Parameter]
    public bool DefaultOpen { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public EventCallback<ChangeDetails<CollapsibleOpenChangeReason>> OnOpenChange { get; set; }

    [Parameter]
    public CollapsibleController? Controller { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    internal CollapsibleControl Control => _control;

    public Task Refresh() => InvokeAsync(StateHasChanged);

    internal ElementReference Trigger
    {
        get => _trigger;
        set => _trigger = value;
    }

    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<bool>(nameof(Open), out var open))
        {
            _openSupplied = true;
            Open = open;
        }

        return base.SetParametersAsync(parameters);
    }

    protected override void OnInitialized() => Controller?.Attach(_control);

    protected override void OnParametersSet()
    {
        _control.Configure(
            _openSupplied || OpenChanged.HasDelegate,
            Open,
            DefaultOpen,
            Disabled,
            OnChange,
            () => _ = _trigger.FocusAsync()
        );
    }

    public void Dispose()
    {
        Controller?.Detach(_control);
        GC.SuppressFinalize(this);
    }

    private void OnChange(bool isOpen, ChangeDetails<CollapsibleOpenChangeReason> details)
    {
        _ = OnOpenChange.InvokeAsync(details);
        if (!details.IsCanceled && OpenChanged.HasDelegate)
        {
            _ = OpenChanged.InvokeAsync(isOpen);
        }
    }
}
