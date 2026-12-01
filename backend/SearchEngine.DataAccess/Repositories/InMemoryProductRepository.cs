using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using SearchEngine.DataAccess.Loaders;

namespace SearchEngine.DataAccess.Repositories;

/// <summary>
/// Ürünleri uygulama ömrü boyunca bellekte tutan repository.
/// Veri constructor'da bir kez yüklenir; sonraki çağrılar dosyaya gitmez.
/// </summary>
public class InMemoryProductRepository : IProductRepository
{
    // Id → Product: GetById için O(1) erişim.
    private readonly Dictionary<int, Product> _products;

    // GetAll her çağrıda yeniden sıralanmasın diye Id sıralı liste bir kez hazırlanır.
    private readonly IReadOnlyList<Product> _sortedProducts;

    /// <summary>Doğrulamada atlanan (geçersiz) ürün sayısı.</summary>
    public int SkippedCount { get; }

    public InMemoryProductRepository(JsonProductLoader loader, string filePath)
    {
        var (products, skipped) = loader.Load(filePath);
        _products = products.ToDictionary(p => p.Id);
        _sortedProducts = products.OrderBy(p => p.Id).ToList();
        SkippedCount = skipped;
    }

    public IReadOnlyList<Product> GetAll() => _sortedProducts;

    public Product? GetById(int id) => _products.GetValueOrDefault(id);
}
