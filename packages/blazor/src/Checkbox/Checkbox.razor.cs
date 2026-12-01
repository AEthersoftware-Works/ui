using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation.Forms;

namespace UiSdk.Blazor;

public class CheckboxView : ToggleView
{
    public CheckboxView()
        : base(allowIndeterminate: true) { }

    [Parameter]
    public CheckboxController? Controller { get; set; }

    protected override void Attach() => Controller?.Attach(Control);

    protected override void Detach() => Controller?.Detach(Control);
}
