using SearchEngine.Business.Analytics;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class PrecisionExperimentRunnerTests
{
    [Fact]
    public void Run_Evaluates16PairsAndSortsByMeanP10ThenMeanP5()
    {
        var runner = new PrecisionExperimentRunner(new FakeEvaluator(), new FakeTestQueryRepository(3),
            new FakeProductRepository(5));

        var result = runner.Run();

        Assert.Equal(3, result.QueryCount);
        Assert.Equal(5, result.ProductCount);
        Assert.Equal(16, result.Results.Count);
        Assert.Equal(16, result.Results.Select(r => (r.Combination.Name, r.Mode)).Distinct().Count());

        // Her ardışık çift: P@10 azalan, P@10 eşitse P@5 azalan.
        for (var i = 1; i < result.Results.Count; i++)
        {
            var previous = result.Results[i - 1];
            var current = result.Results[i];
            Assert.True(previous.MeanPrecisionAt10 > current.MeanPrecisionAt10 ||
                        (previous.MeanPrecisionAt10 == current.MeanPrecisionAt10 &&
                         previous.MeanPrecisionAt5 >= current.MeanPrecisionAt5));
        }

        // Sahte değerlerde en yüksek P@10 (0.8) Boolean modunda iki kez var; P@5'i büyük olan önde.
        Assert.Equal(("Varsayılan", ZoneMatchMode.Boolean), (result.Results[0].Combination.Name, result.Results[0].Mode));
        Assert.Equal(("Eşit", ZoneMatchMode.Boolean), (result.Results[1].Combination.Name, result.Results[1].Mode));
    }

    // Kombinasyon sırasına göre azalan, sıralamayı karıştıran değerler üretir.
    private sealed class FakeEvaluator : IPrecisionEvaluator
    {
        public double PrecisionAtK(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant, int k) =>
            throw new NotSupportedException();

        public CombinationPrecision Evaluate(WeightCombination combination, ZoneMatchMode mode)
        {
            var index = WeightCombinations.All.ToList().IndexOf(combination);
            var isBoolean = mode == ZoneMatchMode.Boolean;
            return new CombinationPrecision
            {
                Combination = combination,
                Mode = mode,
                // İlk iki kombinasyonun Boolean sonuçları P@10'da eşit (0.8), P@5'te farklı.
                MeanPrecisionAt10 = index < 2 && isBoolean ? 0.8 : 0.1 + index * 0.05,
                MeanPrecisionAt5 = isBoolean ? 0.9 - index * 0.1 : 0.2
            };
        }
    }

    private sealed class FakeTestQueryRepository(int count) : ITestQueryRepository
    {
        public IReadOnlyList<TestQuery> GetAll() =>
            Enumerable.Range(1, count).Select(i => new TestQuery { Id = $"q{i}", Query = "x" }).ToList();
    }

    private sealed class FakeProductRepository(int count) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() =>
            Enumerable.Range(1, count).Select(i => new Product { Id = i }).ToList();

        public Product? GetById(int id) => null;
    }
}
