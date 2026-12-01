using System.Text.Json;

namespace UiSdk.Core.Foundation.Storage;

public static class SavedValue
{
    public static string? Read(IKeyValueStore store, string id)
    {
        try
        {
            return store.Get(id);
        }
        catch
        {
            return null;
        }
    }

    public static void Write(IKeyValueStore store, string id, string value)
    {
        try
        {
            store.Set(id, value);
        }
        catch
        {
            // A full or blocked store keeps the value for this visit only.
        }
    }

    public static string ReadAllowed(IKeyValueStore store, string id, IReadOnlyList<string> allowed, string fallback)
    {
        var saved = Read(store, id);
        return saved is not null && allowed.Contains(saved) ? saved : fallback;
    }
}

public static class ResizableLayoutStore
{
    public static string Key(string autoSaveId) => $"ui-sdk-resizable:{autoSaveId}";

    public static double[]? Load(IKeyValueStore store, string autoSaveId, IReadOnlyList<string> panelIds)
    {
        var saved = SavedValue.Read(store, Key(autoSaveId));
        if (saved is null)
        {
            return null;
        }

        try
        {
            var entries = JsonSerializer.Deserialize<Dictionary<string, double[]>>(saved);
            if (entries is null || !entries.TryGetValue(string.Join(",", panelIds), out var layout))
            {
                return null;
            }

            return layout.Length == panelIds.Count ? layout : null;
        }
        catch
        {
            return null;
        }
    }

    public static void Save(IKeyValueStore store, string autoSaveId, IReadOnlyList<string> panelIds, IReadOnlyList<double> layout)
    {
        var key = Key(autoSaveId);
        Dictionary<string, double[]> entries = [];
        var saved = SavedValue.Read(store, key);
        if (saved is not null)
        {
            try
            {
                entries = JsonSerializer.Deserialize<Dictionary<string, double[]>>(saved) ?? [];
            }
            catch
            {
                entries = [];
            }
        }

        entries[string.Join(",", panelIds)] = layout.Select(size => Math.Round(size, 3)).ToArray();
        SavedValue.Write(store, key, JsonSerializer.Serialize(entries));
    }
}
