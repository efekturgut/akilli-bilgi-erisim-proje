using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using SearchEngine.DataAccess.Loaders;

namespace SearchEngine.DataAccess.Repositories;

/// <summary>
/// Test sorgularını uygulama ömrü boyunca bellekte tutan repository.
/// Veri constructor'da bir kez yüklenir ve ürün kataloğuna göre doğrulanır.
/// </summary>
public class InMemoryTestQueryRepository : ITestQueryRepository
{
    private readonly IReadOnlyList<TestQuery> _queries;

    /// <exception cref="InvalidDataException">Alakalı ürün Id'lerinden biri katalogda yoksa.</exception>
    public InMemoryTestQueryRepository(JsonTestQueryLoader loader, string filePath, IProductRepository products)
    {
        var queries = loader.Load(filePath);

        // Katalogda olmayan bir ürün alakalı sayılırsa hiçbir zaman bulunamaz ve Precision'ı haksız yere düşürür.
        foreach (var query in queries)
        {
            foreach (var productId in query.RelevantProductIds)
            {
                if (products.GetById(productId) is null)
                    throw new InvalidDataException(
                        $"Test sorgusu '{query.Id}' katalogda olmayan ürün Id'si içeriyor: {productId} ({filePath})");
            }
        }

        _queries = queries;
    }

    public IReadOnlyList<TestQuery> GetAll() => _queries;
}
