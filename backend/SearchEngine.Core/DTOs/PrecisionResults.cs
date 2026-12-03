using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Tek bir test sorgusunun P@5 ve P@10 sonuçları.</summary>
public class QueryPrecision
{
    public string QueryId { get; init; } = string.Empty;
    public string Query { get; init; } = string.Empty;
    public int RelevantCount { get; init; }
    public double PrecisionAt5 { get; init; }
    public double PrecisionAt10 { get; init; }

    /// <summary>Sıralamadaki ilk 10 ürünün kimlikleri (10'dan az olabilir).</summary>
    public IReadOnlyList<int> RetrievedAt10 { get; init; } = [];
}

/// <summary>Bir ağırlık kombinasyonu ve eşleştirme modu için tüm sorguların precision sonuçları.</summary>
public class CombinationPrecision
{
    public WeightCombination Combination { get; init; } = null!;
    public ZoneMatchMode Mode { get; init; }
    public double MeanPrecisionAt5 { get; init; }
    public double MeanPrecisionAt10 { get; init; }
    public IReadOnlyList<QueryPrecision> Queries { get; init; } = [];
}

/// <summary>Bir precision deneyi çalıştırmasının tüm sonuçları.</summary>
public class PrecisionExperimentResult
{
    public DateTimeOffset RunAt { get; init; }
    public int QueryCount { get; init; }
    public int ProductCount { get; init; }
    public IReadOnlyList<CombinationPrecision> Results { get; init; } = [];
}
