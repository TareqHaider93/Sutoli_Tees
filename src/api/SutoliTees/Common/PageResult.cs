namespace SutoliTees.Common;

/// <summary>
/// The page and sort a list endpoint was asked for. instructions.md §Build item 9: "Lists that
/// can grow are paged, and can be sorted or filtered as the brief asks."
/// </summary>
public sealed record PageQuery
{
    private const int DefaultSize = 20;
    private const int MaxSize = 100;

    /// <summary>One-based, so the first page is page 1 and not page 0.</summary>
    public int Page { get; init; } = 1;

    public int Size { get; init; } = DefaultSize;

    public string? Sort { get; init; }

    public int Skip => (Page - 1) * Size;

    /// <summary>
    /// Clamps a raw query string into a usable page. An out-of-range value is corrected rather
    /// than rejected: a list that cannot grow past a page boundary should not 422 because a
    /// caller asked for page 0.
    /// </summary>
    public static PageQuery From(int? page, int? size, string? sort) => new()
    {
        Page = page is null or < 1 ? 1 : page.Value,
        Size = size is null or < 1 ? DefaultSize : Math.Min(size.Value, MaxSize),
        Sort = string.IsNullOrWhiteSpace(sort) ? null : sort.Trim(),
    };
}

/// <summary>
/// One page of results, with the totals a caller needs to render a pager. The shape is the
/// same for every list, so the front end writes one component for all of them.
/// </summary>
public sealed record PageResult<T>(IReadOnlyList<T> Items, int Page, int Size, int Total)
{
    public int TotalPages => Size <= 0 ? 0 : (int)Math.Ceiling(Total / (double)Size);

    public static PageResult<T> Empty(PageQuery query) => new([], query.Page, query.Size, 0);
}
