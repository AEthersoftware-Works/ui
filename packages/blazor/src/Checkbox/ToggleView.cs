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

    /// <summary>Whether it is checked. Pass it to control it.</summary>
    [Parameter]
    public CheckedState Checked { get; set; }

    /// <summary>Runs when it wants to change. Pair it with Checked for @bind-Checked.</summary>
    [Parameter]
    public EventCallback<CheckedState> CheckedChanged { get; set; }

    /// <summary>Whether it is checked at first, when uncontrolled.</summary>
    [Parameter]
    public CheckedState DefaultChecked { get; set; }

    /// <summary>Stops changes. A trigger stays focusable where the pattern asks.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Keeps it focusable and submitted, but stops changes.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Blocks form submission until it has a value.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>The name it submits under. Without one, it submits nothing.</summary>
    [Parameter]
    public string? Name { get; set; }

    /// <summary>The selected value. Pass it to control the component.</summary>
    [Parameter]
    public string Value { get; set; } = "on";

    /// <summary>Runs when it wants to change. details.Reason says why, and details.Cancel() stops it.</summary>
    [Parameter]
    public EventCallback<ChangeDetails<string>> OnCheckedChange { get; set; }

    /// <summary>Attributes written on this part's element, after its own.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? AdditionalAttributes { get; set; }

    /// <summary>The content inside this part.</summary>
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
