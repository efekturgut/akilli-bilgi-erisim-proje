using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;

namespace SearchEngine.Core.Interfaces;

/// <summary>Ürün kataloğu iş kuralları sözleşmesi (Business katmanında uygulanır).</summary>
public interface IProductService
{
    PagedResult<Product> GetProducts(int page, int pageSize);

    /// <summary>Yalnızca <paramref name="allowedIds"/> içindeki ürünleri sayfalar; null ise tüm ürünler.</summary>
    PagedResult<Product> GetProducts(int page, int pageSize, IReadOnlySet<int>? allowedIds);
    Product? GetById(int id);
}
