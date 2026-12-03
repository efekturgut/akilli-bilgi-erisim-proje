using System.Diagnostics;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Search;

/// <summary>Sorgu ön işlemeyi, bölge skorlamasını, filtrelemeyi ve sayfalamayı birleştirir.</summary>
public sealed class SearchService(
    ITextPreprocessor preprocessor,
    IWeightedZoneScorer scorer,
    IProductFilterService filterService,
    IProductRepository repository) : ISearchService
{
    public SearchResult Search(SearchRequest request)
    {
        // Ön işleme de dahil olmak üzere arama süresini ölç.
        var stopwatch = Stopwatch.StartNew();

        // Sorguya indekslemedeki ön işlemeyi uygula ve terimsiz sorguyu reddet.
        var terms = preprocessor.GetTerms(request.Query);
        if (terms.Count == 0)
            throw new ArgumentException("Geçerli bir arama terimi girin");

        // Ağırlıkları ve varsa filtreyi skorlamadan önce doğrula.
        var weights = request.Weights ?? ZoneWeights.Default;
        if (!weights.TryValidate(out var weightsError))
            throw new ArgumentException(weightsError);

        var filter = request.Filter;
        if (filter is not null && !filter.TryValidate(out var filterError))
            throw new ArgumentException(filterError);

        // Filtre öncesinde skorlanan ürünlerin sayısını kaydet.
        var scored = scorer.Score(terms, weights, request.Mode);
        var candidateCount = scored.Count;

        // Skorlayıcı zaten sadece eşleşen ürünlere bakar. Sonradan uygulanan filtre skor sırasını korur.
        var matches = scored;
        if (filter is { IsEmpty: false })
        {
            var allowedIds = filterService.GetMatchingProductIds(filter);
            matches = scored.Where(item => allowedIds.Contains(item.ProductId)).ToArray();
        }

        // Filtrelenmiş listenin toplamlarını hesapla ve istenen sayfayı al.
        var page = SearchPagination.NormalizePage(request.Page);
        var pageSize = SearchPagination.NormalizePageSize(request.PageSize);
        var totalMatches = matches.Count;
        var totalPages = SearchPagination.TotalPages(totalMatches, pageSize);
        var pageItems = SearchPagination.Slice(matches, page, pageSize);

        // Katalogda bulunamayan ürünleri atla ve kalan ürünlerin genel sırasını koru.
        var hits = new List<SearchHit>(pageItems.Count);
        for (var i = 0; i < pageItems.Count; i++)
        {
            var item = pageItems[i];
            var product = repository.GetById(item.ProductId);
            if (product is null)
                continue;

            hits.Add(new SearchHit
            {
                Rank = (page - 1) * pageSize + i + 1,
                Product = product,
                Score = item.Score,
                ZoneScores = item.ZoneScores,
                MatchedTerms = item.MatchedTerms
            });
        }

        // Arama süresini milisaniye cinsinden üç ondalık basamağa yuvarla.
        stopwatch.Stop();
        return new SearchResult
        {
            Query = request.Query,
            Terms = terms,
            Mode = request.Mode,
            Weights = weights,
            TotalMatches = totalMatches,
            CandidateCount = candidateCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages,
            ElapsedMilliseconds = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 3),
            Items = hits
        };
    }
}
