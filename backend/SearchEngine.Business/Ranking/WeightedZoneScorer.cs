using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Ranking;

/// <summary>Ters indeksteki eşleşmelerden ağırlıklı bölge skorunu hesaplar.</summary>
public sealed class WeightedZoneScorer(
    IZoneIndexService indexService,
    IProductRepository productRepository) : IWeightedZoneScorer
{
    public IReadOnlyList<ScoredProduct> Score(
        IReadOnlyList<string> queryTerms,
        ZoneWeights weights,
        ZoneMatchMode mode)
    {
        // Terimleri tekilleştirirken sorguda ilk görüldükleri sırayı koru.
        var seenTerms = new HashSet<string>(StringComparer.Ordinal);
        var terms = queryTerms.Where(seenTerms.Add).ToArray();
        if (terms.Length == 0)
            return [];

        if (!weights.TryValidate(out var error))
            throw new ArgumentException(error, nameof(weights));
        if (mode is not (ZoneMatchMode.Boolean or ZoneMatchMode.Proportional))
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Geçersiz eşleşme modu.");

        var zones = Enum.GetValues<Zone>();
        var matched = new Dictionary<Zone, Dictionary<int, List<string>>>();
        var candidates = new HashSet<int>();

        // Katalog taranmaz; aday toplarken posting dolaşımının maliyeti O(toplam posting).
        foreach (var zone in zones)
        {
            var matchesByProduct = new Dictionary<int, List<string>>();
            matched.Add(zone, matchesByProduct);

            foreach (var term in terms)
            {
                foreach (var posting in indexService.GetPostings(zone, term))
                {
                    if (!matchesByProduct.TryGetValue(posting.ProductId, out var matchedTerms))
                    {
                        matchedTerms = [];
                        matchesByProduct.Add(posting.ProductId, matchedTerms);
                    }

                    matchedTerms.Add(term);
                    candidates.Add(posting.ProductId);
                }
            }
        }

        var results = new List<ScoredProduct>();
        foreach (var productId in candidates)
        {
            var zoneScores = new Dictionary<Zone, double>(zones.Length);
            var matchedTerms = new Dictionary<Zone, IReadOnlyList<string>>(zones.Length);
            var score = 0.0;

            // Boolean tüm terimleri arar, Proportional eşleşen terimlerin oranını kullanır.
            foreach (var zone in zones)
            {
                IReadOnlyList<string> matches = matched[zone].TryGetValue(productId, out var found) ? found : [];
                var zoneScore = mode == ZoneMatchMode.Boolean
                    ? (matches.Count == terms.Length ? 1.0 : 0.0)
                    : (double)matches.Count / terms.Length;

                matchedTerms.Add(zone, matches);
                zoneScores.Add(zone, zoneScore);
                score += weights.Get(zone) * zoneScore;
            }

            // Sıralamadan önce yuvarla, böylece kayan nokta farkları eşitlikleri bozmaz.
            score = Math.Round(score, 6);
            if (score <= 0)
                continue;

            results.Add(new ScoredProduct
            {
                ProductId = productId,
                Score = score,
                ZoneScores = zoneScores,
                MatchedTerms = matchedTerms
            });
        }

        return results.OrderByDescending(result => result.Score)
            .ThenByDescending(result => productRepository.GetById(result.ProductId)?.Rating ?? 0)
            .ThenBy(result => result.ProductId)
            .ToArray();
    }
}
