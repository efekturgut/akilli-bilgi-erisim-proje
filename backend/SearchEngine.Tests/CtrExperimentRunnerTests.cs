using SearchEngine.Business.Analytics;
using SearchEngine.Business.Filtering;
using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Business.Ranking;
using SearchEngine.Business.Search;
using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class CtrExperimentRunnerTests
{
    [Fact]
    public void Run_RealSearchChain_ReturnsSortedCtrAndMatchingLatencyStatistics()
    {
        var products = new FakeProducts([
            new Product { Id = 1, Title = "Samsung telefon", Brand = "Samsung" },
            new Product { Id = 2, Title = "Telefon kılıf", Brand = "Spigen" },
            new Product { Id = 3, Title = "Tablet", Reviews = ["Samsung telefon"] }
        ]);
        var queries = new FakeQueries([
            new TestQuery { Id = "q1", Query = "samsung", RelevantProductIds = new HashSet<int> { 1 } },
            new TestQuery { Id = "q2", Query = "telefon", RelevantProductIds = new HashSet<int> { 1, 2 } }
        ]);
        var preprocessor = new TextPreprocessor();
        var index = new ZoneIndexService(products, preprocessor);
        var search = new SearchService(preprocessor, new WeightedZoneScorer(index, products),
            new ProductFilterService(products), products);
        var parameters = ClickModelParameters.Default;
        var model = new PositionBasedClickModel(parameters);
        var recording = new RecordingSearch(search);
        var runner = new CtrExperimentRunner(recording, queries, products, preprocessor, model, parameters,
            warmupRuns: 1, measuredRunsPerQuery: 2);
        var before = DateTimeOffset.Now;

        var result = runner.Run();

        var expectedRound = WeightCombinations.All.SelectMany(c =>
            new[] { ZoneMatchMode.Proportional, ZoneMatchMode.Boolean }.SelectMany(mode =>
                queries.GetAll().Select(q => ((ZoneWeights?)c.Weights, mode, q.Query)))).ToArray();
        // CTR, tüm kombinasyonların ısınması ve iki ölçüm turu aynı sırayı izler.
        Assert.Equal(4 * expectedRound.Length, recording.Calls.Count);
        for (var round = 0; round < 4; round++)
            Assert.Equal(expectedRound, recording.Calls.Skip(round * expectedRound.Length).Take(expectedRound.Length));

        Assert.InRange(result.RunAt, before, DateTimeOffset.Now);
        Assert.Equal(parameters, result.Parameters);
        Assert.Equal(2, result.QueryCount);
        Assert.Equal(3, result.ProductCount);
        Assert.Equal(1, result.WarmupRuns);
        Assert.Equal(2, result.MeasuredRunsPerQuery);
        Assert.True(result.IndexBuildMilliseconds > 0);
        Assert.Equal(16, result.Results.Count);
        Assert.Equal(16, result.Latencies.Count);
        Assert.Equal(16, result.Results.Select(r => (r.Combination.Name, r.Mode)).Distinct().Count());
        Assert.Equal(result.Results.OrderByDescending(r => r.MeanEstimatedCtr)
            .ThenByDescending(r => r.MeanFirstResultCtr), result.Results);
        for (var i = 0; i < result.Results.Count; i++)
        {
            var ctr = result.Results[i];
            var latency = result.Latencies[i];
            Assert.Equal((ctr.Combination.Name, ctr.Mode), (latency.CombinationName, latency.Mode));
            Assert.Equal(queries.GetAll().Count * 2, latency.Runs);
            Assert.Equal(2, ctr.Queries.Count);
            Assert.Equal(ctr.Queries.Average(q => q.EstimatedCtr), ctr.MeanEstimatedCtr);
            Assert.Equal(ctr.Queries.Average(q => q.ExpectedClicks), ctr.MeanExpectedClicks);
            Assert.Equal(ctr.Queries.Average(q => q.FirstResultCtr), ctr.MeanFirstResultCtr);
            Assert.All(ctr.Queries, q => Assert.InRange(q.EstimatedCtr, 0, 1));
        }
        // Başlık eşleşmesinde Samsung ürünü önce gelir; ikinci eşleşme alakasızdır.
        var query = result.Results.Single(r => r.Combination.Name == "Varsayılan" &&
            r.Mode == ZoneMatchMode.Proportional).Queries[0];
        Assert.Equal(0.71893, query.EstimatedCtr, precision: 5);
        Assert.Equal(0.7, query.FirstResultCtr, precision: 10);
    }

    private sealed class RecordingSearch(ISearchService inner) : ISearchService
    {
        public List<(ZoneWeights?, ZoneMatchMode, string)> Calls { get; } = [];
        public SearchResult Search(SearchRequest request)
        {
            Calls.Add((request.Weights, request.Mode, request.Query));
            return inner.Search(request);
        }
    }

    private sealed class FakeProducts(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);
    }

    private sealed class FakeQueries(IReadOnlyList<TestQuery> queries) : ITestQueryRepository
    {
        public IReadOnlyList<TestQuery> GetAll() => queries;
    }
}
