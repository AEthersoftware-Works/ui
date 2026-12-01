namespace UiSdk.Core.Foundation.Storage;

public interface IKeyValueStore
{
    string? Get(string key);

    void Set(string key, string value);
}

public sealed class MemoryStore : IKeyValueStore
{
    private readonly Dictionary<string, string> _values = [];

    public string? Get(string key) => _values.GetValueOrDefault(key);

    public void Set(string key, string value) => _values[key] = value;
}
