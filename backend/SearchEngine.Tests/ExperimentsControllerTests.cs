using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.API.Controllers;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public sealed class ExperimentsControllerTests
{
    [Fact]
    public void GetLatest_WhenNoExperiment_Returns404()
    {
        var controller = CreateController(new FakeStore());

        var response = controller.GetLatest();

        var problem = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status404NotFound, problem.StatusCode);
    }

    [Fact]
    public void Run_ReturnsFileNameOnly_AndLatestBecomesAvailable()
    {
        var store = new FakeStore();
        var controller = CreateController(store);

        var response = controller.Run();

        Assert.NotNull(response.Value);
        Assert.Equal("precision-20260101-120000.json", response.Value.SavedFile);
        Assert.DoesNotContain(Path.DirectorySeparatorChar, response.Value.SavedFile);
        Assert.DoesNotContain("experiments", response.Value.SavedFile);
        Assert.Equal("Boolean", response.Value.Results[0].Mode);
        Assert.Equal(0.6, response.Value.Results[0].MeanPrecisionAt10);

        var latest = controller.GetLatest();
        Assert.NotNull(latest.Value);
        Assert.Equal("Test", latest.Value.Results[0].Name);
    }

    private static ExperimentsController CreateController(FakeStore store)
    {
        var controller = new ExperimentsController(new FakeRunner(), store, new FakeQueries());
        // Problem() ProblemDetailsFactory için HttpContext ister.
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }

    private sealed class FakeRunner : IPrecisionExperimentRunner
    {
        public PrecisionExperimentResult Run() => new()
        {
            RunAt = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero),
            QueryCount = 1,
            ProductCount = 10,
            Results =
            [
                new CombinationPrecision
                {
                    Combination = new WeightCombination("Test", "Test kombinasyonu", ZoneWeights.Default),
                    Mode = ZoneMatchMode.Boolean,
                    MeanPrecisionAt5 = 0.8,
                    MeanPrecisionAt10 = 0.6,
                    Queries = [new QueryPrecision { QueryId = "q1", Query = "telefon", RelevantCount = 3 }]
                }
            ]
        };
    }

    private sealed class FakeStore : IExperimentResultStore
    {
        private PrecisionExperimentResult? _latest;

        public string Save(PrecisionExperimentResult result)
        {
            _latest = result;
            return Path.Combine(Path.GetTempPath(), "experiments", "precision-20260101-120000.json");
        }

        public PrecisionExperimentResult? GetLatest() => _latest;
    }

    private sealed class FakeQueries : ITestQueryRepository
    {
        public IReadOnlyList<TestQuery> GetAll() => [];
    }
}
