using UiSdk.Core.Foundation;
using UiSdk.Core.Foundation.Kernel;

namespace UiSdk.Core.Foundation.Disclosure;

public sealed class CollapsibleState
{
    public bool IsOpen { get; init; }

    public bool IsDisabled { get; init; }
}

public sealed class CollapsibleChangeOptions
{
    public CollapsibleOpenChangeReason Reason { get; init; } =
        CollapsibleOpenChangeReason.Imperative;
}

public delegate void CollapsibleOpenChangeHandler(
    bool isOpen,
    ChangeDetails<CollapsibleOpenChangeReason> details
);

public sealed class CollapsibleControl
{
    private readonly Store<CollapsibleState> _store = new(new CollapsibleState());
    private CollapsibleOpenChangeHandler? _onOpenChange;
    private Action? _focus;
    private bool _controlled;
    private bool _started;

    public CollapsibleState State => _store.Get();

    public void Configure(
        bool controlled,
        bool isOpen,
        bool defaultOpen,
        bool isDisabled,
        CollapsibleOpenChangeHandler? onOpenChange,
        Action? focus
    )
    {
        _controlled = controlled;
        _onOpenChange = onOpenChange;
        _focus = focus;
        var current = State;
        var next = controlled ? isOpen : _started ? current.IsOpen : defaultOpen;
        _started = true;
        _store.Set(new CollapsibleState { IsOpen = next, IsDisabled = isDisabled });
    }

    public bool IsOpen() => State.IsOpen;

    public bool SetOpen(bool isOpen, CollapsibleChangeOptions? options = null) =>
        Commit(isOpen, options?.Reason ?? CollapsibleOpenChangeReason.Imperative, fromTrigger: false);

    public bool Open(CollapsibleChangeOptions? options = null) => SetOpen(true, options);

    public bool Close(CollapsibleChangeOptions? options = null) => SetOpen(false, options);

    public bool Toggle(CollapsibleChangeOptions? options = null) => SetOpen(!State.IsOpen, options);

    public bool Press() =>
        Commit(!State.IsOpen, CollapsibleOpenChangeReason.TriggerPress, fromTrigger: true);

    public void Focus() => _focus?.Invoke();

    private bool Commit(bool isOpen, CollapsibleOpenChangeReason reason, bool fromTrigger)
    {
        var state = State;
        if (fromTrigger && state.IsDisabled)
        {
            return false;
        }

        if (state.IsOpen == isOpen)
        {
            return false;
        }

        var details = new ChangeDetails<CollapsibleOpenChangeReason> { Reason = reason };
        _onOpenChange?.Invoke(isOpen, details);
        if (details.IsCanceled)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(new CollapsibleState { IsOpen = isOpen, IsDisabled = state.IsDisabled });
        return true;
    }
}

public sealed class CollapsibleController
{
    private readonly ControllerHost<CollapsibleControl> _host = new();

    public static CollapsibleController Create() => new();

    public bool IsOpen() => _host.Current?.IsOpen() ?? false;

    public bool SetOpen(bool isOpen, CollapsibleChangeOptions? options = null) =>
        _host.Call(nameof(SetOpen), control => control.SetOpen(isOpen, options), false);

    public bool Open(CollapsibleChangeOptions? options = null) =>
        _host.Call(nameof(Open), control => control.Open(options), false);

    public bool Close(CollapsibleChangeOptions? options = null) =>
        _host.Call(nameof(Close), control => control.Close(options), false);

    public bool Toggle(CollapsibleChangeOptions? options = null) =>
        _host.Call(nameof(Toggle), control => control.Toggle(options), false);

    public void Focus() => _host.Call(nameof(Focus), control => control.Focus());

    internal void Attach(CollapsibleControl control) => _host.Attach(control);

    internal void Detach(CollapsibleControl control) => _host.Detach(control);
}
