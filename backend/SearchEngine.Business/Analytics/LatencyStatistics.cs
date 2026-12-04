using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;

namespace SearchEngine.Business.Analytics;

/// <summary>Arama sürelerini giriş örneklerini değiştirmeden özetler.</summary>
public static class LatencyStatistics
{
    public static SearchLatencyStats FromSamples(IReadOnlyList<double> ms, string name, ZoneMatchMode mode)
    {
        if (ms.Count == 0)
            throw new ArgumentException("En az bir süre örneği gereklidir.", nameof(ms));

        var sorted = ms.Order().ToArray();
        var n = sorted.Length;
        // Nearest-rank: 1 tabanlı ceil(0.95 × n) sırasını dizi indeksine dönüştür.
        return new SearchLatencyStats
        {
            CombinationName = name, Mode = mode, Runs = n,
            MeanMs = sorted.Average(),
            MedianMs = n % 2 == 0 ? (sorted[n / 2 - 1] + sorted[n / 2]) / 2 : sorted[n / 2],
            P95Ms = sorted[(int)Math.Ceiling(0.95 * n) - 1],
            MaxMs = sorted[^1]
        };
    }
}
