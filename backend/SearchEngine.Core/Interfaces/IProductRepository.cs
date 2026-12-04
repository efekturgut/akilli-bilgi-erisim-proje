using SearchEngine.Core.Entities;

namespace SearchEngine.Core.Interfaces;

/// <summary>Ürün verisine erişim sözleşmesi (DataAccess katmanında uygulanır).</summary>
public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(int id);
}
