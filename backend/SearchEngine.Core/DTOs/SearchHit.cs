using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;

namespace SearchEngine.Core.DTOs;

/// <summary>Aramada eşleşen tek bir ürünü, sırasını ve skor ayrıntılarını taşır.</summary>
public class SearchHit
{
    /// <summary>Ürünün tüm arama sonuçları içindeki 1 tabanlı sırası.</summary>
    public int Rank { get; init; }

    public required Product Product { get; init; }
    public double Score { get; init; }
    public IReadOnlyDictionary<Zone, double> ZoneScores { get; init; } = new Dictionary<Zone, double>();
    public IReadOnlyDictionary<Zone, IReadOnlyList<string>> MatchedTerms { get; init; } =
        new Dictionary<Zone, IReadOnlyList<string>>();
}
