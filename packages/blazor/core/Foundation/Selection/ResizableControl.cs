namespace UiSdk.Core.Foundation.Selection;

public sealed class ResizableControl
{
    public IReadOnlyList<double> Layout { get; private set; } = [50, 50];

    public void Configure(IReadOnlyList<double>? layout, int panels)
    {
        if (layout is { Count: > 1 })
        {
            Layout = Normalize(layout);
            return;
        }

        var share = 100d / Math.Max(2, panels);
        Layout = Enumerable.Repeat(share, Math.Max(2, panels)).ToArray();
    }

    public bool Nudge(int handle, double delta, double min = 10)
    {
        if (handle < 0 || handle >= Layout.Count - 1)
        {
            return false;
        }

        var next = Layout.ToArray();
        var left = next[handle] + delta;
        var right = next[handle + 1] - delta;
        if (left < min || right < min)
        {
            return false;
        }

        next[handle] = left;
        next[handle + 1] = right;
        Layout = next;
        return true;
    }

    private static IReadOnlyList<double> Normalize(IReadOnlyList<double> layout)
    {
        var total = layout.Sum();
        return total <= 0 ? layout.ToArray() : layout.Select(size => size / total * 100).ToArray();
    }
}
