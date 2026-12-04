using SearchEngine.Business.Analytics;
using SearchEngine.Business.Filtering;
using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Business.Ranking;
using SearchEngine.Business.Search;
using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class PrecisionEvaluatorTests
{
    private readonly PrecisionEvaluator _evaluator;

    public PrecisionEvaluatorTests()
    {
        var products = new FakeProductRepository(
        [
            new Product { Id = 1, Brand = "Samsung", Title = "Samsung Galaxy S24 Kılıf" },
            new Product { Id = 2, Brand = "Spigen", Title = "Spigen iPhone 15 Kılıf" },
            new Product { Id = 3, Brand = "ESR", Title = "ESR Tablet Kılıf" },
            new Product { Id = 4, Brand = "Xiaomi", Title = "Xiaomi Redmi Note 13", Reviews = ["Samsung'dan geçtim"] }
        ]);
        var testQueries = new FakeTestQueryRepository(
        [
            // "kılıf" 1, 2 ve 3'te geçer; yalnızca telefon kılıfları alakalı.
            new TestQuery { Id = "q1", Query = "kılıf", RelevantProductIds = new HashSet<int> { 1, 2 } },
            // "samsung" 1 (başlık+marka) ve 4'te (yorum) geçer; yalnızca 1 alakalı.
            new TestQuery { Id = "q2", Query = "samsung", RelevantProductIds = new HashSet<int> { 1 } }
        ]);

        var preprocessor = new TextPreprocessor();
        var index = new ZoneIndexService(products, preprocessor);
        var searchService = new SearchService(preprocessor, new WeightedZoneScorer(index, products),
            new ProductFilterService(products), products);
        _evaluator = new PrecisionEvaluator(searchService, testQueries);
    }

    [Fact]
    public void PrecisionAtK_CountsRelevantInTopK()
    {
        IReadOnlyList<int> ranked = [1, 2, 3, 4, 5];
        var relevant = new HashSet<int> { 1, 3, 5 };

        Assert.Equal(0.6, _evaluator.PrecisionAtK(ranked, relevant, 5), 3);
        Assert.Equal(0.667, _evaluator.PrecisionAtK(ranked, relevant, 3), 3);
    }

    [Fact]
    public void PrecisionAtK_WithFewerResultsThanK_TreatsMissingAsIrrelevant()
    {
        Assert.Equal(0.3, _evaluator.PrecisionAtK([1, 2, 3], new HashSet<int> { 1, 2, 3 }, 10), 3);
    }

    [Fact]
    public void PrecisionAtK_WithEmptyList_ReturnsZero()
    {
        Assert.Equal(0, _evaluator.PrecisionAtK([], new HashSet<int> { 1 }, 5));
    }

    [Fact]
    public void PrecisionAtK_WithNonPositiveK_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _evaluator.PrecisionAtK([1], new HashSet<int> { 1 }, 0));
    }

    [Fact]
    public void WeightCombinations_HasEightUniqueValidCombinations()
    {
        var all = WeightCombinations.All;

        Assert.Equal(8, all.Count);
        Assert.Equal(8, all.Select(combination => combination.Name).Distinct().Count());
        Assert.All(all, combination => Assert.True(combination.Weights.TryValidate(out _)));
    }

    [Fact]
    public void Evaluate_ComputesPerQueryAndMeanPrecision()
    {
        var combination = WeightCombinations.All[0];

        var result = _evaluator.Evaluate(combination, ZoneMatchMode.Proportional);

        Assert.Same(combination, result.Combination);
        Assert.Equal(ZoneMatchMode.Proportional, result.Mode);
        Assert.Equal(["q1", "q2"], result.Queries.Select(query => query.QueryId));

        // q1: 3 sonuç, 2 alakalı → P@5 = 2/5, P@10 = 2/10.
        var q1 = result.Queries[0];
        Assert.Equal(2, q1.RelevantCount);
        Assert.Equal([1, 2, 3], q1.RetrievedAt10.Order());
        Assert.Equal(0.4, q1.PrecisionAt5, 3);
        Assert.Equal(0.2, q1.PrecisionAt10, 3);

        // q2: başlık+marka eşleşmesi yorumdan önce gelir → [1, 4]; P@5 = 1/5, P@10 = 1/10.
        var q2 = result.Queries[1];
        Assert.Equal([1, 4], q2.RetrievedAt10);
        Assert.Equal(0.2, q2.PrecisionAt5, 3);
        Assert.Equal(0.1, q2.PrecisionAt10, 3);

        Assert.Equal(0.3, result.MeanPrecisionAt5, 3);
        Assert.Equal(0.15, result.MeanPrecisionAt10, 3);
    }

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }

    private sealed class FakeTestQueryRepository(IReadOnlyList<TestQuery> queries) : ITestQueryRepository
    {
        public IReadOnlyList<TestQuery> GetAll() => queries;
    }
}
