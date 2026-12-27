using Microsoft.AspNetCore.Mvc;
using SearchEngine.Business.Products;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IProductFilterService _filterService;

    public ProductsController(IProductService productService, IProductFilterService filterService)
    {
        _productService = productService;
        _filterService = filterService;
    }

    /// <summary>
    /// Ürünleri sayfalı listeler. page &lt; 1 → 1; pageSize 1-100 aralığına sıkıştırılır.
    /// İsteğe bağlı parametrik filtre: category ve brand tekrarlanabilir (aynı alan VEYA),
    /// farklı alanlar VE ile birleşir. Geçersiz filtre 400 döndürür.
    /// </summary>
    [HttpGet]
    public ActionResult<PagedResult<Product>> GetProducts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = ProductService.DefaultPageSize,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] double? minRating = null,
        [FromQuery(Name = "category")] string[]? categories = null,
        [FromQuery(Name = "brand")] string[]? brands = null)
    {
        var filter = new ProductFilter
        {
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            MinRating = minRating,
            // "?category=" gibi boş değerler kriter sayılmaz (arama uç noktasıyla aynı davranış).
            Categories = categories?.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray(),
            Brands = brands?.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray()
        };

        if (!filter.TryValidate(out var error))
            return Problem(error, statusCode: StatusCodes.Status400BadRequest);

        // Filtre boşsa id kümesi hesaplanmaz; liste önceki gibi tüm ürünlerden sayfalanır.
        var allowedIds = filter.IsEmpty ? null : _filterService.GetMatchingProductIds(filter);
        return _productService.GetProducts(page, pageSize, allowedIds);
    }

    /// <summary>Id'ye göre tek ürün döndürür; bulunamazsa 404.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = _productService.GetById(id);
        return product is null ? NotFound() : product;
    }
}
