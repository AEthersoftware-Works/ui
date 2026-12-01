using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public sealed class CarouselControl
{
    private readonly Store<CarouselState> _store = new(new CarouselState());
    private bool _controlled;
    private bool _started;

    public CarouselState State => _store.Get();

    public void Configure(bool controlled, int? page, int defaultPage, int pageCount, bool loop)
    {
        _controlled = controlled;
        var count = Math.Max(1, pageCount);
        var current = State;
        var next = controlled ? page ?? 1 : _started ? current.Page : defaultPage;
        _started = true;
        _store.Set(new CarouselState { Page = Wrap(next, count, loop), PageCount = count, Loop = loop });
    }

    public int GetPage() => State.Page;

    public bool SetPage(int page)
    {
        var next = Wrap(page, State.PageCount, State.Loop);
        if (next == State.Page)
        {
            return false;
        }

        if (_controlled)
        {
            return true;
        }

        _store.Set(new CarouselState { Page = next, PageCount = State.PageCount, Loop = State.Loop });
        return true;
    }

    public bool Next() => SetPage(State.Page + 1);

    public bool Previous() => SetPage(State.Page - 1);

    private static int Wrap(int page, int count, bool loop)
    {
        if (loop)
        {
            var index = (page - 1) % count;
            return (index < 0 ? index + count : index) + 1;
        }

        return Math.Min(count, Math.Max(1, page));
    }
}

public sealed class CarouselState
{
    public int Page { get; init; } = 1;

    public int PageCount { get; init; } = 1;

    public bool Loop { get; init; }
}
