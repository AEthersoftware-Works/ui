using UiSdk.Core.Foundation;

namespace UiSdk.Core.Foundation.Selection;

public enum PaginationPageChangeReason
{
    ItemPress,
    Imperative,
}

public delegate void PaginationPageChangeHandler(
    int page,
    ChangeDetails<PaginationPageChangeReason> details
);

public sealed class PaginationControl
{
    private readonly Store<PaginationState> _store = new(new PaginationState());
    private PaginationPageChangeHandler? _onPageChange;
    private bool _controlled;
    private bool _started;

    public PaginationState State => _store.Get();

    public void Configure(
        bool controlled,
        int? page,
        int defaultPage,
        int pageCount,
        PaginationPageChangeHandler? onPageChange
    )
    {
        _controlled = controlled;
        _onPageChange = onPageChange;
        var count = Math.Max(1, pageCount);
        var current = State;
        var next = Clamp(controlled ? page ?? 1 : _started ? current.Page : defaultPage, count);
        _started = true;
        _store.Set(new PaginationState { Page = next, PageCount = count });
    }

    public int GetPage() => State.Page;

    public bool SetPage(int page, PaginationPageChangeReason reason = PaginationPageChangeReason.Imperative)
    {
        var next = Clamp(page, State.PageCount);
        if (next == State.Page)
        {
            return false;
        }

        var details = new ChangeDetails<PaginationPageChangeReason> { Reason = reason };
        _onPageChange?.Invoke(next, details);
        if (details.IsCanceled || _controlled)
        {
            return !details.IsCanceled && _controlled;
        }

        _store.Set(new PaginationState { Page = next, PageCount = State.PageCount });
        return true;
    }

    public IReadOnlyList<int?> Pages(int siblings = 1, int boundaries = 1)
    {
        var pages = new List<int?>();
        var count = State.PageCount;
        var current = State.Page;
        var included = new SortedSet<int>();
        for (var page = 1; page <= Math.Min(boundaries, count); page++)
        {
            included.Add(page);
        }

        for (var page = Math.Max(1, count - boundaries + 1); page <= count; page++)
        {
            included.Add(page);
        }

        for (var page = Math.Max(1, current - siblings); page <= Math.Min(count, current + siblings); page++)
        {
            included.Add(page);
        }

        var previous = 0;
        foreach (var page in included)
        {
            if (previous > 0 && page - previous > 1)
            {
                pages.Add(null);
            }

            pages.Add(page);
            previous = page;
        }

        return pages;
    }

    private static int Clamp(int page, int pageCount) => Math.Min(pageCount, Math.Max(1, page));
}

public sealed class PaginationState
{
    public int Page { get; init; } = 1;

    public int PageCount { get; init; } = 1;
}
