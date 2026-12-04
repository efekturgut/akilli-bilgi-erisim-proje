using SearchEngine.Business.Filtering;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class ProductFilterServiceTests
{
    private readonly ProductFilterService _service = new(new FakeProductRepository(
    [
        Create(1, "Telefon", "Samsung", 15000, 4.6),
        Create(2, "Telefon", "Apple", 45000, 4.8),
        Create(3, "Kulaklık", "Samsung", 3000, 4.2),
        Create(4, "Kulaklık", "Sony", 9000, 4.7),
        Create(5, "Telefon", "Xiaomi", 10000, 4.0),
        Create(6, "Monitör", "Samsung", 30000, 4.5)
    ]));

    [Fact]
    public void BosFiltre_TumUrunleriDondurur() =>
        AssertIds(new ProductFilter(), 1, 2, 3, 4, 5, 6);

    [Fact]
    public void AyniAlandakiDegerler_VeyaIleBirlesir()
    {
        AssertIds(new ProductFilter { Categories = ["Telefon"] }, 1, 2, 5);
        AssertIds(new ProductFilter { Categories = ["Telefon", "Kulaklık"] }, 1, 2, 3, 4, 5);
    }

    [Fact]
    public void FarkliAlanlar_VeIleBirlesir_MarkaHarfDuyarsiz() =>
        AssertIds(new ProductFilter { Categories = ["Telefon"], Brands = ["samsung"] }, 1);

    [Theory]
    [InlineData(10000, 15000, new[] { 1, 5 })]
    [InlineData(null, 9000, new[] { 3, 4 })]
    [InlineData(30000, null, new[] { 2, 6 })]
    public void FiyatSinirlari_Dahildir(int? min, int? max, int[] expected) =>
        AssertIds(new ProductFilter { MinPrice = min, MaxPrice = max }, expected);

    [Fact]
    public void MinRating_SinirDahildir() =>
        AssertIds(new ProductFilter { MinRating = 4.6 }, 1, 2, 4);

    [Fact]
    public void TumKriterler_Kesisir() =>
        AssertIds(new ProductFilter
        {
            Categories = ["Telefon"], MinPrice = 10000, MaxPrice = 20000, MinRating = 4.5
        }, 1);

    [Fact]
    public void BilinmeyenKategori_BosKumeDondurur() =>
        AssertIds(new ProductFilter { Categories = ["Tablet"] });

    [Fact]
    public void GecersizFiltre_ArgumentExceptionFirlatir() =>
        Assert.Throws<ArgumentException>(() =>
            _service.GetMatchingProductIds(new ProductFilter { MinPrice = 5000, MaxPrice = 1000 }));

    [Fact]
    public void GetOptions_SayilariVeFiyatAraliginiDondurur()
    {
        var options = _service.GetOptions();

        Assert.Equal(new FacetValue("Samsung", 3), options.Brands[0]);
        Assert.Contains(new FacetValue("Telefon", 3), options.Categories);
        Assert.Contains(new FacetValue("Kulaklık", 2), options.Categories);
        Assert.Equal(3000m, options.MinPrice);
        Assert.Equal(45000m, options.MaxPrice);
    }

    private void AssertIds(ProductFilter filter, params int[] expected) =>
        Assert.Equal(expected.Order(), _service.GetMatchingProductIds(filter).Order());

    private static Product Create(int id, string category, string brand, decimal price, double rating) =>
        new() { Id = id, Category = category, Brand = brand, Price = price, Rating = rating };

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }
}
