using System.Diagnostics;
using SearchEngine.Business.Indexing;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Analytics;

/// <summary>Test alakalılık etiketleriyle tahmini CTR ve gerçek arama sürelerini hesaplar.
/// Tıklama varsayımları verilen modelden gelir; kullanıcı tıklama verisi kullanılmaz.</summary>
public sealed class CtrExperimentRunner : ICtrExperimentRunner
{
    private readonly ISearchService _search;
    private readonly ITestQueryRepository _queries;
    private readonly IProductRepository _products;
    private readonly ITextPreprocessor _preprocessor;
    private readonly IClickModel _clickModel;
    private readonly ClickModelParameters _parameters;
    private readonly int _warmupRuns;
    private readonly int _measuredRunsPerQuery;

    public CtrExperimentRunner(ISearchService searchService, ITestQueryRepository testQueryRepository,
        IProductRepository productRepository, ITextPreprocessor preprocessor, IClickModel clickModel,
        ClickModelParameters parameters, int warmupRuns = 5, int measuredRunsPerQuery = 20)
    {
        if (!parameters.TryValidate(out var error))
            throw new ArgumentException(error, nameof(parameters));
        ArgumentOutOfRangeException.ThrowIfNegative(warmupRuns);
        ArgumentOutOfRangeException.ThrowIfLessThan(measuredRunsPerQuery, 1);
        _search = searchService;
        _queries = testQueryRepository;
        _products = productRepository;
        _preprocessor = preprocessor;
        _clickModel = clickModel;
        _parameters = parameters;
        _warmupRuns = warmupRuns;
        _measuredRunsPerQuery = measuredRunsPerQuery;
    }

    public CtrExperimentResult Run()
    {
        var runAt = DateTimeOffset.Now;
        var queries = _queries.GetAll();
        if (queries.Count == 0)
            throw new InvalidOperationException("Deney için en az bir test sorgusu gereklidir.");

        // Üç bağımsız indeks kurulumunun medyanı; canlı arama indeksi değiştirilmez.
        var buildTimes = new double[3];
        for (var i = 0; i < buildTimes.Length; i++)
        {
            var timer = Stopwatch.StartNew();
            _ = new ZoneIndexService(_products, _preprocessor);
            timer.Stop();
            buildTimes[i] = timer.Elapsed.TotalMilliseconds;
        }
        Array.Sort(buildTimes);

        var results = new List<CombinationCtr>();
        var batches = new List<(string Name, ZoneMatchMode Mode, SearchRequest[] Requests, List<double> Samples)>();
        foreach (var combination in WeightCombinations.All)
        foreach (var mode in new[] { ZoneMatchMode.Proportional, ZoneMatchMode.Boolean })
        {
            var requests = queries.Select(query => new SearchRequest
            {
                Query = query.Query, Weights = combination.Weights, Mode = mode,
                Page = 1, PageSize = _parameters.Depth
            }).ToArray();
            var queryResults = new List<QueryCtr>();
            for (var i = 0; i < queries.Count; i++)
            {
                var ids = _search.Search(requests[i]).Items.Select(hit => hit.Product.Id).ToArray();
                var estimate = _clickModel.Estimate(ids, queries[i].RelevantProductIds);
                queryResults.Add(new QueryCtr
                {
                    QueryId = queries[i].Id, Query = queries[i].Query,
                    EstimatedCtr = estimate.EstimatedCtr, ExpectedClicks = estimate.ExpectedClicks,
                    FirstResultCtr = estimate.FirstResultCtr
                });
            }
            results.Add(new CombinationCtr
            {
                Combination = combination, Mode = mode, Queries = queryResults,
                MeanEstimatedCtr = queryResults.Average(q => q.EstimatedCtr),
                MeanExpectedClicks = queryResults.Average(q => q.ExpectedClicks),
                MeanFirstResultCtr = queryResults.Average(q => q.FirstResultCtr)
            });

            batches.Add((combination.Name, mode, requests, new List<double>()));
        }

        // Ölçüm başlamadan tüm kombinasyon × mod × sorgular ısıtılır.
        for (var run = 0; run < _warmupRuns; run++)
            foreach (var batch in batches)
                foreach (var request in batch.Requests)
                    _search.Search(request);

        // Dönüşümlü turlar JIT/önbellek etkisini kombinasyonlara dağıtarak sıra etkisini azaltır.
        for (var run = 0; run < _measuredRunsPerQuery; run++)
        foreach (var batch in batches)
            foreach (var request in batch.Requests)
            {
                var timer = Stopwatch.StartNew();
                _search.Search(request);
                timer.Stop();
                batch.Samples.Add(timer.Elapsed.TotalMilliseconds);
            }
        var latencies = batches.ToDictionary(batch => (batch.Name, batch.Mode),
            batch => LatencyStatistics.FromSamples(batch.Samples, batch.Name, batch.Mode));

        var ordered = results.OrderByDescending(r => r.MeanEstimatedCtr)
            .ThenByDescending(r => r.MeanFirstResultCtr).ToArray();
        return new CtrExperimentResult
        {
            RunAt = runAt, Parameters = _parameters, QueryCount = queries.Count,
            ProductCount = _products.GetAll().Count, IndexBuildMilliseconds = buildTimes[1],
            WarmupRuns = _warmupRuns, MeasuredRunsPerQuery = _measuredRunsPerQuery,
            Results = ordered,
            Latencies = ordered.Select(r => latencies[(r.Combination.Name, r.Mode)]).ToArray()
        };
    }
}
