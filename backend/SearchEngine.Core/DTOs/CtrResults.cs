using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Bir sorgunun tahmini CTR sonuçları; gerçek tıklama verisi kullanılmaz.
/// En az bir tık olasılığı, sonuçlara tıklama olaylarının bağımsız olduğu varsayımıyla hesaplanır.</summary>
public class QueryCtr
{
    public string QueryId { get; init; } = string.Empty;
    public string Query { get; init; } = string.Empty;
    /// <summary>Tahmini en az bir tık olasılığı: 1 − ∏(1 − P(tık, r)).</summary>
    public double EstimatedCtr { get; init; }
    /// <summary>Tahmini tık sayısı: Σ P(tık, r).</summary>
    public double ExpectedClicks { get; init; }
    /// <summary>İlk sıradaki sonucun tahmini tıklanma olasılığı.</summary>
    public double FirstResultCtr { get; init; }
}

/// <summary>Kombinasyon ve mod için tahmini CTR sonuçları.
/// Ortalamalarda her test sorgusunun eşit ağırlık taşıdığı varsayılır.</summary>
public class CombinationCtr
{
    public WeightCombination Combination { get; init; } = null!;
    public ZoneMatchMode Mode { get; init; }
    public double MeanEstimatedCtr { get; init; }
    public double MeanExpectedClicks { get; init; }
    public double MeanFirstResultCtr { get; init; }
    public IReadOnlyList<QueryCtr> Queries { get; init; } = [];
}
