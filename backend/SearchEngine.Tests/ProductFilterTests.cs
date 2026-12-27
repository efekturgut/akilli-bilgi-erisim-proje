using SearchEngine.Core.DTOs;
using Xunit;

namespace SearchEngine.Tests;

public class ProductFilterTests
{
    [Fact]
    public void IsEmpty_HicKriterYokVeyaListelerBossa_True()
    {
        Assert.True(new ProductFilter().IsEmpty);
        Assert.True(new ProductFilter { Categories = [], Brands = [] }.IsEmpty);
    }

    [Theory]
    [InlineData(-1, null, null)]
    [InlineData(null, -1, null)]
    [InlineData(5000, 1000, null)]
    [InlineData(null, null, 6.0)]
    [InlineData(null, null, double.NaN)]
    public void TryValidate_GecersizKriter_FalseVeMesajDoner(int? minPrice, int? maxPrice, double? minRating)
    {
        var filter = new ProductFilter { MinPrice = minPrice, MaxPrice = maxPrice, MinRating = minRating };

        Assert.False(filter.TryValidate(out var error));
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void TryValidate_MinPriceMaxPriceEsit_Gecerli()
    {
        var filter = new ProductFilter { MinPrice = 1000, MaxPrice = 1000 };

        Assert.True(filter.TryValidate(out var error));
        Assert.Null(error);
    }
}
