using SearchEngine.Business.Search;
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

    public PagedResult<Product> GetProducts(int page, int pageSize) => GetProducts(page, pageSize, null);

    public PagedResult<Product> GetProducts(int page, int pageSize, IReadOnlySet<int>? allowedIds)
    {
        // Geçersiz parametreler hata yerine en yakın geçerli değere çekilir.
        if (page < 1) page = 1;
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        // Önce izin verilen id'lerle süzülür; Where repository sırasını (Id sırası) korur.
        IReadOnlyList<Product> all = _repository.GetAll();
        if (allowedIds is not null)
            all = all.Where(product => allowedIds.Contains(product.Id)).ToList();

        // Offset sayfalama: (page - 1) * pageSize kadar ürün atlanır; çok büyük page boş liste verir.
        var items = SearchPagination.Slice(all, page, pageSize);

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
