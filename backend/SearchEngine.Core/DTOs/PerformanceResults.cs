using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Tahmini CTR deneyindeki gerçek arama süresi ölçümlerinin milisaniye cinsinden özeti.
/// Isınma çalıştırmalarının istatistiklere katılmadığı varsayılır.</summary>
public class SearchLatencyStats
{
    public string CombinationName { get; init; } = string.Empty;
    public ZoneMatchMode Mode { get; init; }
    public int Runs { get; init; }
    public double MeanMs { get; init; }
    public double MedianMs { get; init; }
    public double P95Ms { get; init; }
    public double MaxMs { get; init; }
}

/// <summary>Tahmini CTR deneyinin sonuçları, süre ölçümleri ve kullanılan model varsayımları.
/// Tıklamalar modellenir; süreler ölçülür ve gerçek kullanıcı tıklama verisi kullanılmaz.</summary>
public class CtrExperimentResult
{
    public DateTimeOffset RunAt { get; init; }
    public ClickModelParameters Parameters { get; init; } = ClickModelParameters.Default;
    public int QueryCount { get; init; }
    public int ProductCount { get; init; }
    public double IndexBuildMilliseconds { get; init; }
    public int WarmupRuns { get; init; }
    public int MeasuredRunsPerQuery { get; init; }
    public IReadOnlyList<CombinationCtr> Results { get; init; } = [];
    public IReadOnlyList<SearchLatencyStats> Latencies { get; init; } = [];
}
