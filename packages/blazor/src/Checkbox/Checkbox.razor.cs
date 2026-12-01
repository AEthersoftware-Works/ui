using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation.Forms;

namespace UiSdk.Blazor;

public class CheckboxView : ToggleView
{
    public CheckboxView()
        : base(allowIndeterminate: true) { }

    /// <summary>Drives it from anywhere. Create one with the matching Create method.</summary>
    [Parameter]
    public CheckboxController? Controller { get; set; }

    protected override void Attach() => Controller?.Attach(Control);

    protected override void Detach() => Controller?.Detach(Control);
}
