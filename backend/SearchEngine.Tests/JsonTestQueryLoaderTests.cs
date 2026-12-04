using SearchEngine.DataAccess.Loaders;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>JsonTestQueryLoader testleri; her test kendi geçici JSON dosyasını yazar ve sonunda siler.</summary>
public class JsonTestQueryLoaderTests : IDisposable
{
    private readonly string _tempPath = Path.Combine(Path.GetTempPath(), $"test_queries_{Guid.NewGuid():N}.json");
    private readonly JsonTestQueryLoader _loader = new();

    public void Dispose()
    {
        if (File.Exists(_tempPath))
            File.Delete(_tempPath);
    }

    private static string QueryJson(string id, string query, string ids = "[1, 2]") =>
        $$"""{ "id": "{{id}}", "query": "{{query}}", "intent": "niyet", "relevanceRule": "kural", "relevantProductIds": {{ids}} }""";

    private string WriteFile(params string[] queries)
    {
        File.WriteAllText(_tempPath,
            $$"""{ "description": "d", "labelingMethod": "m", "productCount": 2, "queries": [{{string.Join(",", queries)}}] }""");
        return _tempPath;
    }

    [Fact]
    public void Load_ValidFile_MapsAllFields()
    {
        var queries = _loader.Load(WriteFile(QueryJson("q01", "samsung telefon"), QueryJson("q02", "laptop", "[3]")));

        Assert.Equal(2, queries.Count);
        Assert.Equal("q01", queries[0].Id);
        Assert.Equal("samsung telefon", queries[0].Query);
        Assert.Equal("niyet", queries[0].Intent);
        Assert.Equal("kural", queries[0].RelevanceRule);
        Assert.Equal(new HashSet<int> { 1, 2 }, queries[0].RelevantProductIds);
    }

    [Fact]
    public void Load_DuplicateId_ThrowsInvalidDataException()
    {
        var path = WriteFile(QueryJson("q01", "a"), QueryJson("q01", "b"));

        Assert.Throws<InvalidDataException>(() => _loader.Load(path));
    }

    [Fact]
    public void Load_EmptyQuery_ThrowsInvalidDataException()
    {
        var path = WriteFile(QueryJson("q01", "  "));

        Assert.Throws<InvalidDataException>(() => _loader.Load(path));
    }

    [Fact]
    public void Load_MissingFile_ThrowsFileNotFoundException()
    {
        var ex = Assert.Throws<FileNotFoundException>(() => _loader.Load(_tempPath));

        Assert.Contains("bulunamadı", ex.Message);
    }
}
