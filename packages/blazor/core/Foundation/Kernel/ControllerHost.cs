namespace UiSdk.Core.Foundation.Kernel;

public sealed class ControllerHost<T>
    where T : class
{
    public T? Current { get; private set; }

    public bool HasAttached { get; private set; }

    public bool IsAttached => Current is not null;

    public void Attach(T api)
    {
        Current = api;
        HasAttached = true;
    }

    public void Detach(T api)
    {
        if (ReferenceEquals(Current, api))
        {
            Current = null;
        }
    }

    public TResult Call<TResult>(string name, Func<T, TResult> action, TResult missed)
    {
        if (Current is null)
        {
            if (!HasAttached)
            {
                Console.Error.WriteLine(
                    $"{name}() was called before its component attached and did nothing."
                );
            }

            return missed;
        }

        return action(Current);
    }

    public void Call(string name, Action<T> action)
    {
        if (Current is null)
        {
            if (!HasAttached)
            {
                Console.Error.WriteLine(
                    $"{name}() was called before its component attached and did nothing."
                );
            }

            return;
        }

        action(Current);
    }
}
