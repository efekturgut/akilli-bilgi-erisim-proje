using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class ZoneIndexServiceTests
{
    private readonly ZoneIndexService _service = new(new FakeProductRepository(
    [
        new Product
        {
            Id = 1,
            Title = "Apple iPhone 15 Kılıf",
            Brand = "Spigen",
            Reviews = ["Samsung'dan geçtim"]
        },
        new Product { Id = 2, Title = "Samsung Galaxy S24", Brand = "Samsung" },
        new Product
        {
            Id = 3,
            Title = "Apple iPad",
            Brand = "Apple",
            // Üst sınırı sınamak için tek açıklamada 200'den fazla farklı terim.
            Description = string.Join(" ", Enumerable.Range(1, 201).Select(number => $"terim{number}"))
        }
    ]), new TextPreprocessor());

    [Theory]
    [InlineData(Zone.Title, "iphone", 1)]
    [InlineData(Zone.Brand, "iphone", null)]
    [InlineData(Zone.Brand, "spigen", 1)]
    [InlineData(Zone.Title, "spigen", null)]
    [InlineData(Zone.Description, "spigen", null)]
    [InlineData(Zone.Review, "spigen", null)]
    [InlineData(Zone.Title, "samsung", 2)]
    [InlineData(Zone.Brand, "samsung", 2)]
    [InlineData(Zone.Review, "samsung", 1)]
    [InlineData(Zone.Title, "kilif", 1)]
    public void GetPostings_UsesPreprocessedTermsInRequestedZone(Zone zone, string term, int? productId)
    {
        var postings = _service.GetPostings(zone, term);

        if (productId is int id)
            Assert.Equal(id, Assert.Single(postings).ProductId);
        else
            Assert.Empty(postings);
    }

    [Fact]
    public void GetTerms_WithPrefix_ReturnsOnlyMatchingTerms()
    {
        Assert.Equal(["samsung"], _service.GetTerms(Zone.Title, "sa", 20));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(500, 200)]
    public void GetTerms_ClampsTakeToAllowedRange(int take, int expectedCount)
    {
        Assert.Equal(expectedCount, _service.GetTerms(Zone.Description, null, take).Count);
    }

    [Fact]
    public void GetStatistics_SortsTopTermsByDocumentFrequencyThenAlphabetically()
    {
        var statistics = _service.GetStatistics(Zone.Title, topTermCount: 3);

        Assert.Equal(
            [new TermFrequencyInfo("apple", 2), new TermFrequencyInfo("15", 1), new TermFrequencyInfo("galaxy", 1)],
            statistics.TopTerms);
    }

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }
}
