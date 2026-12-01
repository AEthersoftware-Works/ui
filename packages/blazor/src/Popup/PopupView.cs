using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation.Disclosure;
using UiSdk.Core.Foundation.Popups;

namespace UiSdk.Blazor;

public class PopupView : ComponentBase, IDisposable
{
    private readonly CollapsibleControl _control = new();
    private bool _supplied;

    /// <summary>Whether it is open. Pass it to control it.</summary>
    [Parameter]
    public bool Open { get; set; }

    /// <summary>Runs when it wants to open or close. Pair it with Open for @bind-Open.</summary>
    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    /// <summary>Whether it starts open, when uncontrolled.</summary>
    [Parameter]
    public bool DefaultOpen { get; set; }

    /// <summary>Whether Escape can close it. Close parts and triggers always can.</summary>
    [Parameter]
    public bool Dismissible { get; set; } = true;

    /// <summary>The content inside this part.</summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>Attributes written on this part's element, after its own.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    internal CollapsibleControl Control => _control;

    public Task Refresh() => InvokeAsync(StateHasChanged);

    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<bool>(nameof(Open), out var open))
        {
            _supplied = true;
            Open = open;
        }

        return base.SetParametersAsync(parameters);
    }

    protected override void OnParametersSet() =>
        _control.Configure(
            _supplied || OpenChanged.HasDelegate,
            Open,
            DefaultOpen,
            false,
            (isOpen, details) =>
            {
                if (!details.IsCanceled && OpenChanged.HasDelegate)
                {
                    _ = OpenChanged.InvokeAsync(isOpen);
                }
            },
            null
        );

    public Task Toggle()
    {
        _control.Press();
        return Refresh();
    }

    public Task Close()
    {
        if (PopupDismiss.AllowsEscape(Dismissible))
        {
            _control.Close();
        }

        return Refresh();
    }

    public void Dispose() => GC.SuppressFinalize(this);
}
