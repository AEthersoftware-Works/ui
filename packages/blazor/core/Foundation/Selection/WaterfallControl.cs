namespace UiSdk.Core.Foundation.Selection;

public sealed class WaterfallSpan
{
    public required string Value { get; init; }

    public string? Label { get; init; }

    public double Start { get; init; }

    public double Duration { get; init; }

    public IReadOnlyList<WaterfallSpan> Children { get; init; } = [];
}

public sealed class WaterfallControl
{
    private readonly HashSet<string> _expanded = [];
    private string? _selected;

    public string? Selected => _selected;

    public bool IsExpanded(string value) => _expanded.Contains(value);

    public void Select(string? value) => _selected = value;

    public void ToggleExpanded(string value)
    {
        if (!_expanded.Remove(value))
        {
            _expanded.Add(value);
        }
    }

    public static (double Start, double End) Range(IReadOnlyList<WaterfallSpan> items)
    {
        var flat = Flatten(items).ToArray();
        if (flat.Length == 0)
        {
            return (0, 1);
        }

        var start = flat.Min(item => item.Start);
        var end = flat.Max(item => item.Start + item.Duration);
        return end <= start ? (start, start + 1) : (start, end);
    }

    public static IEnumerable<WaterfallSpan> Visible(IReadOnlyList<WaterfallSpan> items, Func<string, bool> expanded)
    {
        foreach (var item in items)
        {
            yield return item;
            if (item.Children.Count > 0 && expanded(item.Value))
            {
                foreach (var child in Visible(item.Children, expanded))
                {
                    yield return child;
                }
            }
        }
    }

    private static IEnumerable<WaterfallSpan> Flatten(IReadOnlyList<WaterfallSpan> items)
    {
        foreach (var item in items)
        {
            yield return item;
            foreach (var child in Flatten(item.Children))
            {
                yield return child;
            }
        }
    }
}
