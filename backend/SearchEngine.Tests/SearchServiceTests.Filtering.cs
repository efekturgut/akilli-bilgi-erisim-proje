using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using Xunit;

namespace SearchEngine.Tests;

public partial class SearchServiceTests
{
    [Theory]
    [InlineData(null, new[] { 1, 4 })]
    [InlineData(10000, new[] { 1 })]
    public void Search_WithCategoryAndOptionalMinPrice_FiltersInScoreOrder(int? minPrice, int[] expectedIds)
    {
        var result = _service.Search(new SearchRequest
        {
            Query = Query,
            Filter = new ProductFilter { Categories = ["Telefon"], MinPrice = minPrice }
        });

        Assert.Equal(4, result.CandidateCount);
        Assert.Equal(expectedIds.Length, result.TotalMatches);
        Assert.Equal(expectedIds, result.Items.Select(hit => hit.Product.Id));
    }

    [Fact]
    public void Search_WithNoMatchingBrand_ReturnsNoItemsOrPages()
    {
        var result = _service.Search(new SearchRequest
        {
            Query = Query,
            Filter = new ProductFilter { Brands = ["Apple"] }
        });

        Assert.Equal(0, result.TotalMatches);
        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalPages);
    }

    [Fact]
    public void Search_OnSecondPage_PreservesGlobalRanks()
    {
        var result = _service.Search(new SearchRequest { Query = Query, Page = 2, PageSize = 2 });

        Assert.Equal([3, 4], result.Items.Select(hit => hit.Rank));
    }

    [Fact]
    public void Search_BeyondLastPage_ReturnsNoItemsAndPreservesTotalMatches()
    {
        var result = _service.Search(new SearchRequest { Query = Query, Page = 99 });

        Assert.Empty(result.Items);
        Assert.Equal(4, result.TotalMatches);
    }

    [Fact]
    public void Search_WithInvalidWeights_ThrowsArgumentException() =>
        Assert.Throws<ArgumentException>(() =>
            _service.Search(new SearchRequest { Query = Query, Weights = new ZoneWeights(0.5, 0.5, 0.5, 0) }));

    [Fact]
    public void Search_WithInvalidPriceRange_ThrowsArgumentException() =>
        Assert.Throws<ArgumentException>(() => _service.Search(new SearchRequest
        {
            Query = Query,
            Filter = new ProductFilter { MinPrice = 5000, MaxPrice = 100 }
        }));
}
