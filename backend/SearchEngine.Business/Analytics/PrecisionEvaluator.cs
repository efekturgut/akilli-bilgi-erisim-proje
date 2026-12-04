using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Analytics;

/// <summary>Test sorgularını arama servisiyle çalıştırıp Precision@5 ve Precision@10 ölçer.</summary>
public sealed class PrecisionEvaluator(ISearchService searchService, ITestQueryRepository testQueryRepository)
    : IPrecisionEvaluator
{
    private const int TopK = 10;

    public double PrecisionAtK(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant, int k)
    {
        if (k <= 0)
            throw new ArgumentOutOfRangeException(nameof(k), k, "k sıfırdan büyük olmalıdır.");

        // Payda her zaman k: k'dan az sonuç dönerse eksik sıralar alakasız sayılır.
        var relevantInTopK = rankedIds.Take(k).Count(relevant.Contains);
        return (double)relevantInTopK / k;
    }

    public CombinationPrecision Evaluate(WeightCombination combination, ZoneMatchMode mode)
    {
        var queries = testQueryRepository.GetAll()
            .Select(testQuery =>
            {
                // Sıralamayı arama servisi yapar; filtresiz ilk sayfanın ilk 10 sonucu yeterlidir.
                var result = searchService.Search(new SearchRequest
                {
                    Query = testQuery.Query,
                    Weights = combination.Weights,
                    Mode = mode,
                    Page = 1,
                    PageSize = TopK
                });
                var rankedIds = result.Items.Select(hit => hit.Product.Id).ToList();

                return new QueryPrecision
                {
                    QueryId = testQuery.Id,
                    Query = testQuery.Query,
                    RelevantCount = testQuery.RelevantProductIds.Count,
                    PrecisionAt5 = PrecisionAtK(rankedIds, testQuery.RelevantProductIds, 5),
                    PrecisionAt10 = PrecisionAtK(rankedIds, testQuery.RelevantProductIds, 10),
                    RetrievedAt10 = rankedIds
                };
            })
            .ToList();

        // Hiç test sorgusu yoksa ortalamalar 0 kabul edilir.
        return new CombinationPrecision
        {
            Combination = combination,
            Mode = mode,
            MeanPrecisionAt5 = queries.Count > 0 ? queries.Average(query => query.PrecisionAt5) : 0,
            MeanPrecisionAt10 = queries.Count > 0 ? queries.Average(query => query.PrecisionAt10) : 0,
            Queries = queries
        };
    }
}
