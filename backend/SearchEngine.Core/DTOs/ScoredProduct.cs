using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Bir ürünün toplam skoru, bölge skorları ve bölgelerde eşleşen sorgu terimleri.</summary>
public class ScoredProduct
{
    public int ProductId { get; init; }
    public double Score { get; init; }
    public IReadOnlyDictionary<Zone, double> ZoneScores { get; init; } = new Dictionary<Zone, double>();
    public IReadOnlyDictionary<Zone, IReadOnlyList<string>> MatchedTerms { get; init; } =
        new Dictionary<Zone, IReadOnlyList<string>>();
}
