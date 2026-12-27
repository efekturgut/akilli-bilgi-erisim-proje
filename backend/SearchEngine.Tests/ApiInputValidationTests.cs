using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.API.Controllers;
using SearchEngine.Business.Filtering;
using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Business.Products;
using SearchEngine.Business.Ranking;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>Hatalı sorgu parametrelerinin 500 yerine beklenen yanıtı verdiğini doğrular.</summary>
public sealed class ApiInputValidationTests
{
    private const string ModeError = "Eşleşme modu Proportional veya Boolean olmalıdır.";
    private const string ZoneError = "Geçersiz bölge. Title, Brand, Description veya Review girin.";

    private readonly FakeProductRepository _repository = new(
    [
        new Product { Id = 1, Title = "Samsung Galaxy", Brand = "Samsung", Category = "Telefon", Rating = 4 },
        new Product { Id = 2, Title = "Sony Kulaklık", Brand = "Sony", Category = "Kulaklık", Rating = 5 }
    ]);
    private readonly TextPreprocessor _preprocessor = new();

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GetProducts_BlankCategoryAndBrand_AreIgnored(string? blank)
    {
        var response = CreateProductsController().GetProducts(categories: [blank!], brands: [blank!]);

        Assert.Equal(2, response.Value!.TotalCount);
    }

    [Fact]
    public void GetProducts_NaNMinRating_Returns400() =>
        AssertBadRequest(CreateProductsController().GetProducts(minRating: double.NaN).Result,
            "En düşük puan 0 ile 5 arasında olmalıdır.");

    [Theory]
    [InlineData("1")]
    [InlineData("2")]
    [InlineData("yok")]
    public void InvalidMode_IsRejectedWithTurkishMessage(string mode)
    {
        var controller = WithHttpContext(new RankingController(
            new WeightedZoneScorer(CreateIndex(), _repository), _preprocessor, new ProductService(_repository)));

        AssertBadRequest(controller.Score(new RankingScoreRequest("samsung", Mode: mode)).Result, ModeError);

        Assert.Null(new SearchQuery { Query = "samsung", Mode = mode }.ToSearchRequest(out var error));
        Assert.Equal(ModeError, error);
    }

    [Theory]
    [InlineData("9")]
    [InlineData("0")]
    [InlineData("yok")]
    public void InvalidZone_Returns400(string zone)
    {
        var controller = WithHttpContext(new IndexController(
            CreateIndex(), _preprocessor, new ProductService(_repository)));

        AssertBadRequest(controller.GetTerms(zone).Result, ZoneError);
        AssertBadRequest(controller.GetPostings(zone, "samsung").Result, ZoneError);
    }

    private ZoneIndexService CreateIndex() => new(_repository, _preprocessor);

    private ProductsController CreateProductsController() => WithHttpContext(
        new ProductsController(new ProductService(_repository), new ProductFilterService(_repository)));

    // Problem() ProblemDetailsFactory için HttpContext ister.
    private static T WithHttpContext<T>(T controller) where T : ControllerBase
    {
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }

    private static void AssertBadRequest(ActionResult? result, string expectedDetail)
    {
        var response = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, response.StatusCode);
        Assert.Equal(expectedDetail, Assert.IsType<ProblemDetails>(response.Value).Detail);
    }

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }
}
