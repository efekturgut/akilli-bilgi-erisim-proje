namespace SearchEngine.Business.Search;

/// <summary>Arama sonuçları için sayfa sınırlarını ve dilimlerini hesaplar.</summary>
public static class SearchPagination
{
    public static int NormalizePage(int page) => Math.Max(1, page);

    public static int NormalizePageSize(int size) => size <= 0 ? 20 : Math.Min(size, 100);

    public static int TotalPages(int total, int size) =>
        total > 0 ? (total - 1) / NormalizePageSize(size) + 1 : 0;

    public static IReadOnlyList<T> Slice<T>(IReadOnlyList<T> list, int page, int size)
    {
        size = NormalizePageSize(size);

        // Çok büyük sayfa numaralarında başlangıç konumunun taşmasını önle.
        var offset = (long)(NormalizePage(page) - 1) * size;
        if (offset >= list.Count)
            return [];

        return list.Skip((int)offset).Take(size).ToArray();
    }
}
