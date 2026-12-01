using Microsoft.AspNetCore.Mvc;
using SearchEngine.Business.Products;
using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>Ürünleri sayfalı listeler. page &lt; 1 → 1; pageSize 1-100 aralığına sıkıştırılır.</summary>
    [HttpGet]
    public ActionResult<PagedResult<Product>> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = ProductService.DefaultPageSize)
        => _productService.GetProducts(page, pageSize);

    /// <summary>Id'ye göre tek ürün döndürür; bulunamazsa 404.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _productService.GetById(id);
        return product is null ? NotFound() : product;
    }
}
