namespace UiSdk.Core.Foundation.Lists;

public static class ListQuery
{
    public static IReadOnlyList<string> Contains(IReadOnlyList<string> items, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return items;
        }

        return items.Where(item => item.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
    }

    public static string? Typeahead(IReadOnlyList<string> items, string prefix, int from)
    {
        if (items.Count == 0 || prefix.Length == 0)
        {
            return null;
        }

        for (var offset = 1; offset <= items.Count; offset++)
        {
            var item = items[(from + offset) % items.Count];
            if (item.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return item;
            }
        }

        return null;
    }
}
