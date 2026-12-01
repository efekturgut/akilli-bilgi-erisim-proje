using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Products;

/// <summary>
/// Ürün kataloğu iş kuralları: sayfalama parametrelerini doğrular ve repository'den veri döndürür.
/// </summary>
public class ProductService : IProductService
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public PagedResult<Product> GetProducts(int page, int pageSize)
    {
        // Geçersiz parametreler hata yerine en yakın geçerli değere çekilir.
        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var all = _repository.GetAll();

        // Offset sayfalama: (page - 1) * pageSize kadar ürün atlanır.
        var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<Product>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = all.Count
        };
    }

    public Product? GetById(int id) => _repository.GetById(id);
}
