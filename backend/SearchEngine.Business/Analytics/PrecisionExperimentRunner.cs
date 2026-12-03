using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Analytics;

/// <summary>8 ağırlık kombinasyonunu iki eşleştirme moduyla (toplam 16 deney) değerlendirir.</summary>
public sealed class PrecisionExperimentRunner(
    IPrecisionEvaluator evaluator,
    ITestQueryRepository testQueryRepository,
    IProductRepository productRepository) : IPrecisionExperimentRunner
{
    private static readonly ZoneMatchMode[] Modes = [ZoneMatchMode.Proportional, ZoneMatchMode.Boolean];

    public PrecisionExperimentResult Run()
    {
        var runAt = DateTimeOffset.Now;

        // Her kombinasyon × mod çifti için sorgu bazlı ve ortalama precision hesaplanır.
        // En iyi sonuç en üstte olsun: önce MeanP@10, eşitlikte MeanP@5 azalan.
        var results = WeightCombinations.All
            .SelectMany(_ => Modes, evaluator.Evaluate)
            .OrderByDescending(result => result.MeanPrecisionAt10)
            .ThenByDescending(result => result.MeanPrecisionAt5)
            .ToList();

        return new PrecisionExperimentResult
        {
            RunAt = runAt,
            QueryCount = testQueryRepository.GetAll().Count,
            ProductCount = productRepository.GetAll().Count,
            Results = results
        };
    }
}
