using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Forms;

namespace UiSdk.Blazor;

public abstract class ToggleView : ComponentBase, IDisposable
{
    private readonly ToggleControl _control;
    private bool _checkedSupplied;
    private ElementReference _root;

    protected ToggleView(bool allowIndeterminate)
    {
        _control = new ToggleControl(allowIndeterminate);
    }

    [Parameter]
    public CheckedState Checked { get; set; }

    [Parameter]
    public EventCallback<CheckedState> CheckedChanged { get; set; }

    [Parameter]
    public CheckedState DefaultChecked { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool ReadOnly { get; set; }

    [Parameter]
    public bool Required { get; set; }

    [Parameter]
    public string? Name { get; set; }

    [Parameter]
    public string Value { get; set; } = "on";

    [Parameter]
    public EventCallback<ChangeDetails<string>> OnCheckedChange { get; set; }

    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    protected ToggleControl Control => _control;

    protected ElementReference Root
    {
        get => _root;
        set => _root = value;
    }

    protected CheckboxSnapshot Snapshot => _control.Snapshot;

    protected string AriaChecked =>
        Snapshot.Indeterminate ? "mixed" : Snapshot.Checked ? "true" : "false";

    public override Task SetParametersAsync(ParameterView parameters)
    {
        if (parameters.TryGetValue<CheckedState>(nameof(Checked), out var checkedState))
        {
            _checkedSupplied = true;
            Checked = checkedState;
        }

        return base.SetParametersAsync(parameters);
    }

    protected override void OnParametersSet()
    {
        _control.Configure(
            _checkedSupplied || CheckedChanged.HasDelegate,
            Checked,
            DefaultChecked,
            Disabled,
            ReadOnly,
            Required,
            Name,
            Value,
            OnChange,
            () => _ = _root.FocusAsync()
        );
    }

    protected Task Press()
    {
        var before = _control.GetChecked();
        var changed = _control.Toggle(new CheckboxChangeOptions { Reason = CheckboxChangeReason.Press });
        return changed || _control.GetChecked() != before
            ? InvokeAsync(StateHasChanged)
            : Task.CompletedTask;
    }

    protected override void OnInitialized() => Attach();

    public void Dispose()
    {
        Detach();
        GC.SuppressFinalize(this);
    }

    protected abstract void Attach();

    protected abstract void Detach();

    private void OnChange(CheckedState next, ChangeDetails<string> details)
    {
        _ = OnCheckedChange.InvokeAsync(details);
        if (!details.IsCanceled && CheckedChanged.HasDelegate)
        {
            _ = CheckedChanged.InvokeAsync(next);
        }
    }
}
