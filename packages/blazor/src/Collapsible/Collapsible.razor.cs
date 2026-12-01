using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class CollapsibleView : ComponentBase, IDisposable
{
    private readonly CollapsibleControl _control = new();
    private bool _openSupplied;
    private ElementReference _trigger;

    /// <summary>Whether it is open. Pass it to control it.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Runs when it wants to open or close. Pair it with Open for @bind-Open.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Whether it starts open, when uncontrolled.</summary>
    [Parameter]
    public bool DefaultOpen { get; set; }

    /// <summary>Stops changes. A trigger stays focusable where the pattern asks.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Runs when it wants to open or close. details.Reason says why, and details.Cancel() stops it.</summary>
    [Parameter]
    public EventCallback<ChangeDetails<CollapsibleOpenChangeReason>> OnOpenChange { get; set; }

    /// <summary>Drives it from anywhere. Create one with the matching Create method.</summary>
    [Parameter]
    public CollapsibleController? Controller { get; set; }

    /// <summary>The content inside this part.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Attributes written on this part's element, after its own.</summary>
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
