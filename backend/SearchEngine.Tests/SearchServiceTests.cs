using SearchEngine.Business.Filtering;
using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Business.Ranking;
using SearchEngine.Business.Search;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public partial class SearchServiceTests
{
    private const string Query = "samsung kılıf";
    private readonly SearchService _service;

    public SearchServiceTests()
    {
        var repository = new FakeProductRepository(
        [
            new Product
            {
                Id = 1, Category = "Telefon", Brand = "Samsung", Title = "Samsung Galaxy S24",
                Price = 30000, Rating = 4.5
            },
            new Product
            {
                Id = 2, Category = "Teknolojik Aksesuarlar", Brand = "Spigen",
                Title = "Spigen Samsung Galaxy S24 Kılıf", Description = "Samsung uyumlu kılıf",
                Price = 600, Rating = 4.8
            },
            new Product
            {
                Id = 3, Category = "Teknolojik Aksesuarlar", Brand = "ESR",
                Title = "ESR Samsung Galaxy A55 Kılıf", Price = 500, Rating = 4.2
            },
            new Product
            {
                Id = 4, Category = "Telefon", Brand = "Xiaomi", Title = "Xiaomi Redmi Note 13",
                Reviews = ["Samsung'dan geçtim"], Price = 9000, Rating = 4.0
            }
        ]);
        var preprocessor = new TextPreprocessor();
        var index = new ZoneIndexService(repository, preprocessor);
        _service = new SearchService(preprocessor, new WeightedZoneScorer(index, repository),
            new ProductFilterService(repository), repository);
    }

    [Fact]
    public void Search_WithoutFilter_ReturnsScoredProductsWithConsecutiveRanks()
    {
        var result = _service.Search(new SearchRequest { Query = Query });

        Assert.Equal(4, result.CandidateCount);
        Assert.Equal(4, result.TotalMatches);
        Assert.Equal(2, result.Items[0].Product.Id);
        Assert.Equal([1, 2, 3, 4], result.Items.Select(hit => hit.Rank));
    }

    [Fact]
    public void Search_PreprocessesQueryAndUsesDefaultWeights()
    {
        var result = _service.Search(new SearchRequest { Query = Query, Weights = null });

        Assert.Equal(["samsung", "kilif"], result.Terms);
        Assert.Equal(ZoneWeights.Default, result.Weights);
        Assert.True(result.ElapsedMilliseconds >= 0);
    }

    [Fact]
    public void Search_WithOnlyStopWords_ThrowsArgumentException()
    {
        var error = Assert.Throws<ArgumentException>(() =>
            _service.Search(new SearchRequest { Query = "ve için" }));

        Assert.Equal("Geçerli bir arama terimi girin", error.Message);
    }

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }
}
