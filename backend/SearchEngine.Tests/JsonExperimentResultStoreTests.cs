using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.DataAccess.Repositories;
using Xunit;

namespace SearchEngine.Tests;

public sealed class JsonExperimentResultStoreTests : IDisposable
{
    // Klasör henüz yok; Save'in oluşturması beklenir.
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"precision-test-{Guid.NewGuid():N}");
    private readonly JsonExperimentResultStore _store;

    public JsonExperimentResultStoreTests() => _store = new JsonExperimentResultStore(_directory);

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }

    private static PrecisionExperimentResult CreateResult() => new()
    {
        RunAt = new DateTimeOffset(2026, 12, 3, 14, 5, 9, TimeSpan.FromHours(3)),
        QueryCount = 1,
        ProductCount = 10,
        Results =
        [
            new CombinationPrecision
            {
                Combination = new WeightCombination("Başlık+Marka", "Başlık ve marka, diğerleri yok",
                    new ZoneWeights(0.5, 0.5, 0, 0)),
                Mode = ZoneMatchMode.Boolean,
                MeanPrecisionAt5 = 0.6,
                MeanPrecisionAt10 = 0.25,
                Queries =
                [
                    new QueryPrecision
                    {
                        QueryId = "q01", Query = "iphone kılıf", RelevantCount = 4,
                        PrecisionAt5 = 0.6, PrecisionAt10 = 0.25, RetrievedAt10 = [3, 1, 2]
                    }
                ]
            }
        ]
    };

    [Fact]
    public void GetLatest_WithoutSavedResult_ReturnsNull()
    {
        Assert.Null(_store.GetLatest());
    }

    [Fact]
    public void Save_CreatesDirectoryAndFourFiles()
    {
        var path = _store.Save(CreateResult());

        Assert.Equal(Path.Combine(_directory, "precision-20261203-140509.json"), path);
        Assert.Equal(
            ["latest.json", "precision-20261203-140509.json", "precision-by-query.csv", "precision-summary.csv"],
            Directory.GetFiles(_directory).Select(Path.GetFileName).Order());
    }

    [Fact]
    public void GetLatest_AfterSave_ReturnsSameValues()
    {
        var saved = CreateResult();
        _store.Save(saved);

        var loaded = _store.GetLatest();

        Assert.NotNull(loaded);
        Assert.Equal(saved.RunAt, loaded.RunAt);
        Assert.Equal(saved.QueryCount, loaded.QueryCount);
        Assert.Equal(saved.ProductCount, loaded.ProductCount);
        var expected = saved.Results[0];
        var actual = Assert.Single(loaded.Results);
        Assert.Equal(expected.Combination, actual.Combination);
        Assert.Equal(expected.Mode, actual.Mode);
        Assert.Equal(expected.MeanPrecisionAt5, actual.MeanPrecisionAt5);
        Assert.Equal(expected.MeanPrecisionAt10, actual.MeanPrecisionAt10);
        var query = Assert.Single(actual.Queries);
        Assert.Equal("q01", query.QueryId);
        Assert.Equal("iphone kılıf", query.Query);
        Assert.Equal(4, query.RelevantCount);
        Assert.Equal([3, 1, 2], query.RetrievedAt10);
    }

    [Fact]
    public void Save_WritesCsvWithDotDecimalSeparator()
    {
        _store.Save(CreateResult());

        var summary = File.ReadAllLines(Path.Combine(_directory, "precision-summary.csv"));
        var byQuery = File.ReadAllLines(Path.Combine(_directory, "precision-by-query.csv"));

        // Virgül içeren açıklama tırnaklanır; ondalıklar noktalıdır.
        Assert.Equal("Başlık+Marka,\"Başlık ve marka, diğerleri yok\",Boolean,0.6,0.25,0.5,0.5,0,0", summary[1]);
        Assert.Equal("Başlık+Marka,Boolean,q01,iphone kılıf,4,0.6,0.25", byQuery[1]);
    }
}
