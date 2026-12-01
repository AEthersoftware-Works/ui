namespace UiSdk.Core.Foundation.Toast;

public sealed class ToastItem
{
    public required string Id { get; init; }

    public required string Title { get; init; }

    public string? Description { get; init; }
}

public sealed class ToastStore
{
    private readonly List<ToastItem> _items = [];

    public IReadOnlyList<ToastItem> Items => _items;

    public ToastItem Add(string title, string? description = null)
    {
        var item = new ToastItem
        {
            Id = Guid.NewGuid().ToString("N"),
            Title = title,
            Description = description,
        };
        _items.Add(item);
        return item;
    }

    public bool Dismiss(string id) => _items.RemoveAll(item => item.Id == id) > 0;

    public void Clear() => _items.Clear();
}
