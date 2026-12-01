using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;

namespace SearchEngine.Core.Interfaces;

/// <summary>Ürün kataloğu iş kuralları sözleşmesi (Business katmanında uygulanır).</summary>
public interface IProductService
{
    PagedResult<Product> GetProducts(int page, int pageSize);
    Product? GetById(int id);
}
