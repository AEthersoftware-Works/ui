using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation.Disclosure;

namespace UiSdk.Blazor;

public class PopupView : ComponentBase, IDisposable
{
    private readonly CollapsibleControl _control = new();
    private bool _supplied;

    [Parameter]
    public bool Open { get; set; }

    [Parameter]
    public EventCallback<bool> OpenChanged { get; set; }

    [Parameter]
    public bool DefaultOpen { get; set; }

    [Parameter]
    public bool Dismissible { get; set; } = true;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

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
        if (Dismissible)
        {
            _control.Close();
        }

        return Refresh();
    }

    public void Dispose() => GC.SuppressFinalize(this);
}
