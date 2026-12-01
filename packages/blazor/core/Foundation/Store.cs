namespace UiSdk.Core.Foundation;

public delegate void StoreListener(bool liveOnly, bool delivered, IReadOnlyList<string> changed);

public sealed class Store<T>
    where T : class
{
    private static readonly Func<T, T, IReadOnlyList<string>> Diff = BuildDiff();

    private readonly HashSet<string> _live;
    private readonly List<StoreListener> _listeners = [];
    private T _state;

    public Store(T initial, params IEnumerable<string> live)
    {
        _state = initial;
        _live = [.. live];
    }

    public int Renders { get; private set; }

    public int Writes { get; private set; }

    public T Get() => _state;

    public void Set(T next, bool delivered = false)
    {
        var changed = Diff(_state, next);
        if (changed.Count == 0)
        {
            return;
        }

        _state = next;
        var liveOnly = _live.Count > 0 && changed.All(_live.Contains);
        if (!liveOnly)
        {
            Renders++;
        }

        if (!delivered)
        {
            Writes++;
        }

        foreach (var listener in _listeners.ToArray())
        {
            listener(liveOnly, delivered, changed);
        }
    }

    public Action Subscribe(StoreListener listener)
    {
        _listeners.Add(listener);
        return () => _listeners.Remove(listener);
    }

    private static Func<T, T, IReadOnlyList<string>> BuildDiff()
    {
        var props = typeof(T)
            .GetProperties()
            .Where(property => property.CanRead && property.GetMethod!.IsPublic)
            .ToArray();
        return (previous, next) =>
        {
            var changed = new List<string>();
            foreach (var property in props)
            {
                if (!Equals(property.GetValue(previous), property.GetValue(next)))
                {
                    changed.Add(property.Name);
                }
            }

            return changed;
        };
    }
}
