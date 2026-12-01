namespace UiSdk.Core.Foundation.Motion;

public sealed class Presence
{
    public bool IsOpen { get; private set; }

    public bool IsMounted { get; private set; }

    public bool IsExiting { get; private set; }

    public void SetOpen(bool open, bool animate)
    {
        if (open)
        {
            IsOpen = true;
            IsMounted = true;
            IsExiting = false;
            return;
        }

        IsOpen = false;
        if (!animate || !IsMounted)
        {
            IsMounted = false;
            IsExiting = false;
            return;
        }

        IsExiting = true;
    }

    public void Finish()
    {
        if (!IsOpen)
        {
            IsMounted = false;
            IsExiting = false;
        }
    }
}
