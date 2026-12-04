using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

public sealed record ClickPositionResponse(int Rank, double Examination, double ClickIfRelevant, double ClickIfNotRelevant);
public sealed record ClickParametersResponse(double RelevantAttractiveness, double NonRelevantAttractiveness,
    int Depth, IReadOnlyList<ClickPositionResponse> Positions);
public sealed record QueryCtrResponse(string QueryId, string Query, double EstimatedCtr, double ExpectedClicks, double FirstResultCtr);
public sealed record CombinationCtrResponse(string Name, string Description, ZoneWeights Weights, string Mode,
    double MeanEstimatedCtr, double MeanExpectedClicks, double MeanFirstResultCtr, IReadOnlyList<QueryCtrResponse> Queries);
public sealed record LatencyResponse(string Name, string Mode, int Runs, double MeanMs, double MedianMs, double P95Ms, double MaxMs);
public record CtrExperimentResponse(DateTimeOffset RunAt, int QueryCount, int ProductCount,
    double IndexBuildMilliseconds, int WarmupRuns, int MeasuredRunsPerQuery, ClickModelParameters Parameters,
    IReadOnlyList<CombinationCtrResponse> Results, IReadOnlyList<LatencyResponse> Latencies);
public sealed record CtrRunResponse(DateTimeOffset RunAt, int QueryCount, int ProductCount,
    double IndexBuildMilliseconds, int WarmupRuns, int MeasuredRunsPerQuery, ClickModelParameters Parameters,
    IReadOnlyList<CombinationCtrResponse> Results, IReadOnlyList<LatencyResponse> Latencies,
    string SavedFile, long ElapsedMilliseconds)
    : CtrExperimentResponse(RunAt, QueryCount, ProductCount, IndexBuildMilliseconds, WarmupRuns,
        MeasuredRunsPerQuery, Parameters, Results, Latencies);

public sealed record ExperimentSummaryRow(string Name, string Mode, ZoneWeights Weights,
    double? PrecisionAt5, double? PrecisionAt10, double? EstimatedCtr, double? ExpectedClicks,
    double? FirstResultCtr, double? MedianMs, double? P95Ms);
public sealed record ExperimentSummaryResponse(DateTimeOffset? PrecisionRunAt, DateTimeOffset? CtrRunAt,
    IReadOnlyList<ExperimentSummaryRow> Results);

/// <summary>Tahmini CTR deneyini ve modelin varsayılan parametrelerini sunar.</summary>
[ApiController]
[Route("api/experiments")]
public sealed class CtrExperimentsController(ICtrExperimentRunner runner, ICtrResultStore store,
    IClickModel model, ClickModelParameters parameters, IExperimentResultStore precisionStore) : ControllerBase
{
    [HttpGet("ctr/parameters")]
    public ActionResult<ClickParametersResponse> GetParameters() => new ClickParametersResponse(
        parameters.RelevantAttractiveness, parameters.NonRelevantAttractiveness, parameters.Depth,
        Enumerable.Range(1, parameters.Depth).Select(rank => new ClickPositionResponse(rank,
            model.ExaminationProbability(rank), model.ClickProbability(rank, true),
            model.ClickProbability(rank, false))).ToArray());

    [HttpGet("ctr/latest")]
    public ActionResult<CtrExperimentResponse> GetLatest()
    {
        var latest = store.GetLatest();
        return latest is null ? Problem("Henüz CTR deneyi çalıştırılmadı", statusCode: 404) : ToResponse(latest);
    }

    [HttpPost("ctr/run")]
    public ActionResult<CtrRunResponse> Run()
    {
        var timer = Stopwatch.StartNew();
        var result = runner.Run();
        var path = store.Save(result);
        timer.Stop();
        var response = ToResponse(result);
        // Sunucunun klasör yapısını paylaşmadan yalnızca dosya adını döndür.
        return new CtrRunResponse(response.RunAt, response.QueryCount, response.ProductCount,
            response.IndexBuildMilliseconds, response.WarmupRuns, response.MeasuredRunsPerQuery,
            response.Parameters, response.Results, response.Latencies, Path.GetFileName(path), timer.ElapsedMilliseconds);
    }

    [HttpGet("summary")]
    public ActionResult<ExperimentSummaryResponse> GetSummary()
    {
        var precision = precisionStore.GetLatest();
        var ctr = store.GetLatest();
        if (precision is null && ctr is null)
            return Problem("Henüz deney çalıştırılmadı", statusCode: 404);
        var precisionRows = (precision?.Results ?? []).ToDictionary(r => (r.Combination.Name, r.Mode));
        var ctrRows = (ctr?.Results ?? []).ToDictionary(r => (r.Combination.Name, r.Mode));
        var latencies = (ctr?.Latencies ?? []).ToDictionary(r => (r.CombinationName, r.Mode));
        // Tam dış birleştirme: eksik deney tarafındaki metrikler null kalır.
        var rows = precisionRows.Keys.Union(ctrRows.Keys).Select(key =>
        {
            precisionRows.TryGetValue(key, out var p);
            ctrRows.TryGetValue(key, out var c);
            latencies.TryGetValue(key, out var latency);
            return new ExperimentSummaryRow(key.Name, key.Mode.ToString(),
                (c?.Combination ?? p!.Combination).Weights, p?.MeanPrecisionAt5, p?.MeanPrecisionAt10,
                c?.MeanEstimatedCtr, c?.MeanExpectedClicks, c?.MeanFirstResultCtr,
                c is null ? null : latency?.MedianMs, c is null ? null : latency?.P95Ms);
        }).OrderByDescending(r => r.EstimatedCtr).ToArray();
        return new ExperimentSummaryResponse(precision?.RunAt, ctr?.RunAt, rows);
    }

    private static CtrExperimentResponse ToResponse(CtrExperimentResult result) => new(
        result.RunAt, result.QueryCount, result.ProductCount, result.IndexBuildMilliseconds,
        result.WarmupRuns, result.MeasuredRunsPerQuery, result.Parameters,
        result.Results.Select(r => new CombinationCtrResponse(r.Combination.Name, r.Combination.Description,
            r.Combination.Weights, r.Mode.ToString(), r.MeanEstimatedCtr, r.MeanExpectedClicks, r.MeanFirstResultCtr,
            r.Queries.Select(q => new QueryCtrResponse(q.QueryId, q.Query, q.EstimatedCtr,
                q.ExpectedClicks, q.FirstResultCtr)).ToArray())).ToArray(),
        result.Latencies.Select(l => new LatencyResponse(l.CombinationName, l.Mode.ToString(), l.Runs,
            l.MeanMs, l.MedianMs, l.P95Ms, l.MaxMs)).ToArray());
}
