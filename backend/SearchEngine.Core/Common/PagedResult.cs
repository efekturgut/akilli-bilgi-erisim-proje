namespace SearchEngine.Core.Common;

/// <summary>
/// Sayfalanmış liste sonucu. TotalPages, TotalCount ve PageSize'dan hesaplanır.
/// </summary>
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }

    /// <summary>Toplam sayfa sayısı (yukarı yuvarlanır); PageSize 0 ise 0.</summary>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling(TotalCount / (double)PageSize) : 0;
}
