using Microsoft.AspNetCore.Components;
using UiSdk.Core.Foundation.Forms;

namespace UiSdk.Blazor;

public class SwitchView : ToggleView
{
    public SwitchView()
        : base(allowIndeterminate: false) { }

    [Parameter]
    public SwitchController? Controller { get; set; }

    protected override void Attach() => Controller?.Attach(Control);

    protected override void Detach() => Controller?.Detach(Control);
}
