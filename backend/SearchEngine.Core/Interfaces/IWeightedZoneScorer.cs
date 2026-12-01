using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Sorgu terimlerine ve bölge ağırlıklarına göre ürünleri puanlayan sözleşme.</summary>
public interface IWeightedZoneScorer
{
    /// <summary>
    /// Skoru sıfırdan büyük ürünleri skor azalan, ardından rating azalan ve ProductId artan sırada döndürür.
    /// </summary>
    IReadOnlyList<ScoredProduct> Score(
        IReadOnlyList<string> queryTerms,
        ZoneWeights weights,
        ZoneMatchMode mode);
}
