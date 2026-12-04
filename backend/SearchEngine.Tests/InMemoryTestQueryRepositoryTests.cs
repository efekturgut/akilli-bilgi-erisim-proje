using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using SearchEngine.DataAccess.Loaders;
using SearchEngine.DataAccess.Repositories;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>InMemoryTestQueryRepository'nin ürün kataloğuyla doğrulamasını test eder.</summary>
public class InMemoryTestQueryRepositoryTests : IDisposable
{
    private readonly string _tempPath = Path.Combine(Path.GetTempPath(), $"test_queries_{Guid.NewGuid():N}.json");

    public void Dispose()
    {
        if (File.Exists(_tempPath))
            File.Delete(_tempPath);
    }

    /// <summary>Yalnızca verilen Id'leri içeren sahte ürün kataloğu.</summary>
    private sealed class FakeProductRepository(params int[] ids) : IProductRepository
    {
        private readonly List<Product> _products = ids.Select(id => new Product { Id = id }).ToList();
        public IReadOnlyList<Product> GetAll() => _products;
        public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
    }

    private string WriteFile(string relevantIds)
    {
        File.WriteAllText(_tempPath,
            $$"""{ "queries": [ { "id": "q01", "query": "telefon", "relevantProductIds": {{relevantIds}} } ] }""");
        return _tempPath;
    }

    [Fact]
    public void Constructor_AllIdsInCatalog_LoadsQueries()
    {
        var repo = new InMemoryTestQueryRepository(new JsonTestQueryLoader(), WriteFile("[1, 2]"), new FakeProductRepository(1, 2, 3));

        Assert.Single(repo.GetAll());
    }

    [Fact]
    public void Constructor_UnknownProductId_ThrowsWithQueryAndId()
    {
        var path = WriteFile("[1, 99]");

        var ex = Assert.Throws<InvalidDataException>(() =>
            new InMemoryTestQueryRepository(new JsonTestQueryLoader(), path, new FakeProductRepository(1, 2)));

        Assert.Contains("q01", ex.Message);
        Assert.Contains("99", ex.Message);
    }
}
