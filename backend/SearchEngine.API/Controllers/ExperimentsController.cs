using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.Business.Analytics;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

public sealed record WeightCombinationResponse(string Name, string Description, ZoneWeights Weights);

public sealed record TestQueryResponse(string Id, string Query, string Intent, string RelevanceRule, int RelevantCount);

public sealed record QueryPrecisionResponse(
    string QueryId,
    string Query,
    int RelevantCount,
    double PrecisionAt5,
    double PrecisionAt10,
    IReadOnlyList<int> RetrievedAt10);

public sealed record CombinationPrecisionResponse(
    string Name,
    string Description,
    ZoneWeights Weights,
    string Mode,
    double MeanPrecisionAt5,
    double MeanPrecisionAt10,
    IReadOnlyList<QueryPrecisionResponse> Queries);

public sealed record PrecisionExperimentResponse(
    DateTimeOffset RunAt,
    int QueryCount,
    int ProductCount,
    IReadOnlyList<CombinationPrecisionResponse> Results);

public sealed record PrecisionRunResponse(
    DateTimeOffset RunAt,
    int QueryCount,
    int ProductCount,
    IReadOnlyList<CombinationPrecisionResponse> Results,
    string SavedFile,
    long ElapsedMilliseconds);

[ApiController]
[Route("api/experiments/precision")]
public sealed class ExperimentsController(
    IPrecisionExperimentRunner runner,
    IExperimentResultStore store,
    ITestQueryRepository testQueries) : ControllerBase
{
    /// <summary>Deneyde karşılaştırılan ağırlık kombinasyonlarını döndürür.</summary>
    [HttpGet("combinations")]
    public ActionResult<IReadOnlyList<WeightCombinationResponse>> GetCombinations() =>
        WeightCombinations.All.Select(c => new WeightCombinationResponse(c.Name, c.Description, c.Weights)).ToArray();

    /// <summary>Test sorgularını döndürür; alakalı ürün kimlikleri yerine yalnızca sayısı verilir.</summary>
    [HttpGet("queries")]
    public ActionResult<IReadOnlyList<TestQueryResponse>> GetQueries() =>
        testQueries.GetAll()
            .Select(q => new TestQueryResponse(q.Id, q.Query, q.Intent, q.RelevanceRule, q.RelevantProductIds.Count))
            .ToArray();

    /// <summary>En son kaydedilen deney sonucunu döndürür.</summary>
    [HttpGet("latest")]
    public ActionResult<PrecisionExperimentResponse> GetLatest()
    {
        var latest = store.GetLatest();
        if (latest is null)
            return Problem("Henüz deney çalıştırılmadı", statusCode: StatusCodes.Status404NotFound);

        return new PrecisionExperimentResponse(latest.RunAt, latest.QueryCount, latest.ProductCount, ToResponses(latest));
    }

    /// <summary>Deneyi çalıştırır, sonucu kaydeder ve döndürür.</summary>
    [HttpPost("run")]
    public ActionResult<PrecisionRunResponse> Run()
    {
        var stopwatch = Stopwatch.StartNew();
        var result = runner.Run();
        var savedPath = store.Save(result);
        stopwatch.Stop();

        // Sunucunun disk yapısı dışarı sızmasın diye yalnızca dosya adı döndürülür.
        return new PrecisionRunResponse(result.RunAt, result.QueryCount, result.ProductCount, ToResponses(result),
            Path.GetFileName(savedPath), stopwatch.ElapsedMilliseconds);
    }

    private static IReadOnlyList<CombinationPrecisionResponse> ToResponses(PrecisionExperimentResult result) =>
        result.Results.Select(r => new CombinationPrecisionResponse(
            r.Combination.Name,
            r.Combination.Description,
            r.Combination.Weights,
            r.Mode.ToString(),
            r.MeanPrecisionAt5,
            r.MeanPrecisionAt10,
            r.Queries.Select(q => new QueryPrecisionResponse(
                q.QueryId, q.Query, q.RelevantCount, q.PrecisionAt5, q.PrecisionAt10, q.RetrievedAt10)).ToArray()))
        .ToArray();
}
