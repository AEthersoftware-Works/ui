namespace UiSdk.Core.Foundation.Selection;

public sealed class TreeControl
{
    private readonly HashSet<string> _expanded = [];
    private string? _selected;

    public string? Selected => _selected;

    public bool IsExpanded(string value) => _expanded.Contains(value);

    public bool IsSelected(string value) => _selected == value;

    public void Select(string value) => _selected = value;

    public void ToggleExpanded(string value)
    {
        if (!_expanded.Remove(value))
        {
            _expanded.Add(value);
        }
    }

    public void Expand(string value) => _expanded.Add(value);
}
