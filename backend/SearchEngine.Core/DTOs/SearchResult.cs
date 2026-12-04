using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Arama sonuçlarının bir sayfasını, kullanılan arama ayarlarını ve ölçülen süreyi taşır.</summary>
public class SearchResult
{
    public string Query { get; init; } = string.Empty;
    public IReadOnlyList<string> Terms { get; init; } = [];
    public ZoneMatchMode Mode { get; init; }
    public ZoneWeights Weights { get; init; } = ZoneWeights.Default;

    /// <summary>Filtre uygulandıktan sonra eşleşen toplam ürün sayısı.</summary>
    public int TotalMatches { get; init; }

    /// <summary>Filtre uygulanmadan önce skorlanan ürün sayısı.</summary>
    public int CandidateCount { get; init; }

    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public double ElapsedMilliseconds { get; init; }
    public IReadOnlyList<SearchHit> Items { get; init; } = [];
}
