using SearchEngine.Business.Products;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>ProductService sayfalama ve Id ile getirme kurallarının testleri.</summary>
public class ProductServiceTests
{
    /// <summary>Bellekteki sabit listeyi döndüren basit sahte repository.</summary>
    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(p => p.Id == id);
    }

    // Id'leri 1..25 olan 25 ürün.
    private static ProductService CreateService() =>
        new(new FakeProductRepository(
            Enumerable.Range(1, 25).Select(i => new Product { Id = i, Title = $"Ürün {i}" }).ToList()));

    [Fact]
    public void GetProducts_SecondPage_ReturnsCorrectSlice()
    {
        var result = CreateService().GetProducts(page: 2, pageSize: 10);

        Assert.Equal(10, result.Items.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(11, result.Items[0].Id);
    }

    [Fact]
    public void GetProducts_PageSizeAboveMax_IsClampedTo100()
    {
        var result = CreateService().GetProducts(page: 1, pageSize: 500);

        Assert.Equal(100, result.PageSize);
    }

    [Fact]
    public void GetProducts_AllowedIds_FiltersAndKeepsIdOrder()
    {
        var result = CreateService().GetProducts(page: 1, pageSize: 10, new HashSet<int> { 9, 2, 5 });

        Assert.Equal(3, result.TotalCount);
        Assert.Equal([2, 5, 9], result.Items.Select(p => p.Id));
    }

    [Fact]
    public void GetProducts_EmptyAllowedIds_ReturnsNoProducts()
    {
        var result = CreateService().GetProducts(page: 1, pageSize: 10, new HashSet<int>());

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }

    [Fact]
    public void GetProducts_PageZero_BecomesOne()
    {
        var result = CreateService().GetProducts(page: 0, pageSize: 10);

        Assert.Equal(1, result.Page);
        Assert.Equal(1, result.Items[0].Id);
    }

    [Fact]
    public void GetProducts_VeryLargePage_ReturnsNoItems()
    {
        var result = CreateService().GetProducts(page: int.MaxValue, pageSize: 100);

        Assert.Empty(result.Items);
        Assert.Equal(25, result.TotalCount);
    }

    [Fact]
    public void GetById_UnknownId_ReturnsNull()
    {
        Assert.Null(CreateService().GetById(999));
    }
}
