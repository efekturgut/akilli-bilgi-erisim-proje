using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.API.Controllers;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public sealed class CtrExperimentsControllerTests
{
    private static readonly WeightCombination Combination = new("Test", "Test açıklaması", ZoneWeights.Default);
    private static CtrExperimentsController Create(Store store, PrecisionStore? precision = null) =>
        new(new Runner(), store, new Model(), new ClickModelParameters(Depth: 3), precision ?? new PrecisionStore())
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };

    [Fact]
    public void Latest_Missing_Returns404()
    {
        var response = Assert.IsType<ObjectResult>(Create(new Store()).GetLatest().Result);
        Assert.Equal(404, response.StatusCode);
        Assert.Equal("Henüz CTR deneyi çalıştırılmadı", Assert.IsType<ProblemDetails>(response.Value).Detail);
    }

    [Fact]
    public void Run_SavesAndReturnsOnlyFileName()
    {
        var controller = Create(new Store());
        var response = controller.Run().Value!;
        Assert.Equal("ctr-test.json", response.SavedFile);
        Assert.DoesNotContain('/', response.SavedFile);
        Assert.DoesNotContain('\\', response.SavedFile);
        Assert.Equal("Boolean", response.Results[0].Mode);
        Assert.Equal(0.7, controller.GetLatest().Value!.Results[0].MeanEstimatedCtr);
    }

    [Fact]
    public void Parameters_UsesModelForEachPosition()
    {
        var response = Create(new Store()).GetParameters().Value!;
        Assert.Equal(3, response.Depth);
        Assert.Equal(3, response.Positions.Count);
        for (var rank = 1; rank <= 3; rank++)
            Assert.Equal(new ClickPositionResponse(rank, 1d / rank, 0.7 / rank, 0.1 / rank), response.Positions[rank - 1]);
    }

    [Fact]
    public void Summary_JoinsByNameAndMode_WithNullsForMissingSide()
    {
        var store = new Store();
        store.Save(new Runner().Run());
        var precision = new PrecisionStore { Latest = new PrecisionExperimentResult
        {
            RunAt = DateTimeOffset.UtcNow,
            Results = [new CombinationPrecision { Combination = Combination, Mode = ZoneMatchMode.Boolean,
                MeanPrecisionAt5 = 0.8, MeanPrecisionAt10 = 0.6 },
                new CombinationPrecision { Combination = Combination, Mode = ZoneMatchMode.Proportional }]
        } };
        var response = Create(store, precision).GetSummary().Value!;
        Assert.Equal(precision.Latest.RunAt, response.PrecisionRunAt);
        Assert.Equal(store.GetLatest()!.RunAt, response.CtrRunAt);
        Assert.Equal(2, response.Results.Count);
        var joined = response.Results[0];
        Assert.Equal("Boolean", joined.Mode);
        Assert.Equal(0.6, joined.PrecisionAt10);
        Assert.Equal(0.7, joined.EstimatedCtr);
        Assert.Equal(1.2, joined.MedianMs);
        var missing = response.Results[1];
        Assert.Equal("Proportional", missing.Mode);
        Assert.Null(missing.EstimatedCtr);
        Assert.Null(missing.ExpectedClicks);
        Assert.Null(missing.FirstResultCtr);
        Assert.Null(missing.MedianMs);
        Assert.Null(missing.P95Ms);
        var ctrOnly = Assert.Single(Create(store).GetSummary().Value!.Results);
        Assert.Null(ctrOnly.PrecisionAt5);
        Assert.Null(ctrOnly.PrecisionAt10);
        Assert.Null(Create(new Store(), precision).GetSummary().Value!.CtrRunAt);
    }

    [Fact]
    public void Summary_BothMissing_Returns404() =>
        Assert.Equal(404, Assert.IsType<ObjectResult>(Create(new Store()).GetSummary().Result).StatusCode);

    private sealed class Model : IClickModel
    {
        public double ExaminationProbability(int rank) => 1d / rank;
        public double ClickProbability(int rank, bool relevant) => (relevant ? 0.7 : 0.1) / rank;
        public ClickEstimate Estimate(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant) => throw new NotSupportedException();
    }
    private sealed class Runner : ICtrExperimentRunner
    {
        public CtrExperimentResult Run() => new()
        {
            RunAt = DateTimeOffset.UtcNow, Parameters = ClickModelParameters.Default,
            Results = [new CombinationCtr { Combination = Combination, Mode = ZoneMatchMode.Boolean,
                MeanEstimatedCtr = 0.7, MeanExpectedClicks = 0.8, MeanFirstResultCtr = 0.7 }],
            Latencies = [new SearchLatencyStats { CombinationName = "Test", Mode = ZoneMatchMode.Boolean,
                MedianMs = 1.2, P95Ms = 2.3 }]
        };
    }
    private sealed class Store : ICtrResultStore
    {
        private CtrExperimentResult? _latest;
        public CtrExperimentResult? GetLatest() => _latest;
        public string Save(CtrExperimentResult result)
        {
            _latest = result;
            return Path.Combine(Path.GetTempPath(), "experiments", "ctr-test.json");
        }
    }
    private sealed class PrecisionStore : IExperimentResultStore
    {
        public PrecisionExperimentResult? Latest { get; init; }
        public PrecisionExperimentResult? GetLatest() => Latest;
        public string Save(PrecisionExperimentResult result) => throw new NotSupportedException();
    }
}
