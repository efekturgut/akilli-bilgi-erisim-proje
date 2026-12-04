using System.Globalization;
using System.Text.Json;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.DataAccess.Repositories;
using Xunit;

namespace SearchEngine.Tests;

public sealed class JsonCtrResultStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"ctr-test-{Guid.NewGuid():N}");
    public void Dispose()
    {
        if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
    }

    private static CtrExperimentResult CreateResult() => new()
    {
        RunAt = new DateTimeOffset(2026, 12, 4, 14, 5, 9, TimeSpan.FromHours(3)),
        Parameters = new ClickModelParameters(0.8, 0.2, 3), QueryCount = 1, ProductCount = 10,
        IndexBuildMilliseconds = 12.345678, WarmupRuns = 5, MeasuredRunsPerQuery = 20,
        Results = [new CombinationCtr
        {
            Combination = new WeightCombination("Başlık", "Başlık, \"marka\"", ZoneWeights.Default),
            Mode = ZoneMatchMode.Boolean, MeanEstimatedCtr = 0.765432, MeanExpectedClicks = 1.234567,
            MeanFirstResultCtr = 0.8,
            Queries = [new QueryCtr { QueryId = "q1", Query = "telefon, \"kılıf\"\r\nyeni",
                EstimatedCtr = 0.765432, ExpectedClicks = 1.234567, FirstResultCtr = 0.8 }]
        }],
        Latencies = Enumerable.Range(1, 16).Select(i => new SearchLatencyStats
        {
            CombinationName = $"c{i}", Mode = ZoneMatchMode.Boolean, Runs = 20,
            MeanMs = 1.234567, MedianMs = 1.111111, P95Ms = 2.222222, MaxMs = 3.333333
        }).ToArray()
    };

    [Fact]
    public void GetLatest_WithoutRecord_ReturnsNull() => Assert.Null(new JsonCtrResultStore(_directory).GetLatest());

    [Fact]
    public void Save_CreatesFiveFilesAndRoundTripsRoundedValues()
    {
        var store = new JsonCtrResultStore(_directory);
        var original = CreateResult();
        var path = store.Save(original);
        Assert.Equal(Path.Combine(_directory, "ctr-20261204-140509.json"), path);
        Assert.Equal(new[] { "ctr-20261204-140509.json", "ctr-by-query.csv", "ctr-summary.csv", "latency.csv", "latest.json" },
            Directory.GetFiles(_directory).Select(Path.GetFileName).Order());
        var loaded = store.GetLatest();
        Assert.NotNull(loaded);
        Assert.Equal(original.RunAt, loaded.RunAt);
        Assert.Equal(original.Parameters, loaded.Parameters);
        Assert.Equal(original.QueryCount, loaded.QueryCount);
        Assert.Equal(original.ProductCount, loaded.ProductCount);
        Assert.Equal(5, loaded.WarmupRuns);
        Assert.Equal(20, loaded.MeasuredRunsPerQuery);
        Assert.Equal(12.3457, loaded.IndexBuildMilliseconds);
        var row = Assert.Single(loaded.Results);
        Assert.Equal(original.Results[0].Combination, row.Combination);
        Assert.Equal(ZoneMatchMode.Boolean, row.Mode);
        Assert.Equal(0.7654, row.MeanEstimatedCtr);
        Assert.Equal(1.2346, row.MeanExpectedClicks);
        Assert.Equal(0.8, row.MeanFirstResultCtr);
        var query = Assert.Single(row.Queries);
        Assert.Equal("q1", query.QueryId);
        Assert.Equal(original.Results[0].Queries[0].Query, query.Query);
        Assert.Equal(0.7654, query.EstimatedCtr);
        Assert.Equal(1.2346, query.ExpectedClicks);
        Assert.Equal(0.8, query.FirstResultCtr);
        Assert.Equal(16, loaded.Latencies.Count);
        Assert.All(loaded.Latencies, l =>
        {
            Assert.Equal(20, l.Runs);
            Assert.Equal(1.2346, l.MeanMs);
            Assert.Equal(1.1111, l.MedianMs);
            Assert.Equal(2.2222, l.P95Ms);
            Assert.Equal(3.3333, l.MaxMs);
        });
        Assert.Equal(12.345678, original.IndexBuildMilliseconds);
        Assert.False(File.ReadAllBytes(path).Take(3).SequenceEqual(new byte[] { 239, 187, 191 }));
        using var json = JsonDocument.Parse(File.ReadAllText(path));
        Assert.Equal("Boolean", json.RootElement.GetProperty("results")[0].GetProperty("mode").GetString());
    }

    [Fact]
    public void Save_CsvUsesInvariantNumbersBomAndRfc4180Escaping()
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            new JsonCtrResultStore(_directory).Save(CreateResult());
            var summary = File.ReadAllLines(Path.Combine(_directory, "ctr-summary.csv"));
            Assert.Equal("Başlık,\"Başlık, \"\"marka\"\"\",Boolean,0.7654,1.2346,0.8000,0.4000,0.3000,0.2000,0.1000", summary[1]);
            Assert.Contains("\"telefon, \"\"kılıf\"\"\r\nyeni\",0.7654,1.2346,0.8000",
                File.ReadAllText(Path.Combine(_directory, "ctr-by-query.csv")));
            var latency = File.ReadAllLines(Path.Combine(_directory, "latency.csv"));
            Assert.Equal(17, latency.Length);
            Assert.Equal("c1,Boolean,20,1.2346,1.1111,2.2222,3.3333", latency[1]);
            foreach (var file in new[] { "ctr-summary.csv", "ctr-by-query.csv", "latency.csv" })
                Assert.Equal(new byte[] { 239, 187, 191 }, File.ReadAllBytes(Path.Combine(_directory, file)).Take(3));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
