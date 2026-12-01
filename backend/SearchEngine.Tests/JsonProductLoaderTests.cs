using SearchEngine.DataAccess.Loaders;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>
/// JsonProductLoader testleri. Her test kendi geçici JSON dosyasını yazar;
/// dosya Dispose sırasında (test sonunda) silinir.
/// </summary>
public class JsonProductLoaderTests : IDisposable
{
    private readonly string _tempPath = Path.Combine(Path.GetTempPath(), $"products_{Guid.NewGuid():N}.json");
    private readonly JsonProductLoader _loader = new();

    public void Dispose()
    {
        if (File.Exists(_tempPath))
            File.Delete(_tempPath);
    }

    /// <summary>Geçerli alanlarla tek bir ürün JSON nesnesi üretir; reviews ve rating değiştirilebilir.</summary>
    private static string ProductJson(int id, double rating = 4.5, string reviews = "[\"iyi\"]") =>
        $$"""
        {
          "id": {{id}},
          "title": "Ürün {{id}}",
          "brand": "Marka",
          "description": "Açıklama",
          "category": "Telefon",
          "price": 100,
          "rating": {{rating.ToString(System.Globalization.CultureInfo.InvariantCulture)}},
          "reviews": {{reviews}}
        }
        """;

    private string WriteJson(params string[] products)
    {
        File.WriteAllText(_tempPath, "[" + string.Join(",", products) + "]");
        return _tempPath;
    }

    [Fact]
    public void Load_ValidTwoProducts_LoadsAllAndSkipsNone()
    {
        var path = WriteJson(ProductJson(1), ProductJson(2));

        var (products, skipped) = _loader.Load(path);

        Assert.Equal(2, products.Count);
        Assert.Equal(0, skipped);
    }

    [Fact]
    public void Load_DuplicateId_ThrowsInvalidDataException()
    {
        var path = WriteJson(ProductJson(1), ProductJson(1));

        Assert.Throws<InvalidDataException>(() => _loader.Load(path));
    }

    [Fact]
    public void Load_RatingOutOfRange_ProductIsSkipped()
    {
        var path = WriteJson(ProductJson(1), ProductJson(2, rating: 7));

        var (products, skipped) = _loader.Load(path);

        Assert.Single(products);
        Assert.Equal(1, skipped);
    }

    [Fact]
    public void Load_NullReviews_LoadsWithEmptyReviewList()
    {
        var path = WriteJson(ProductJson(1, reviews: "null"));

        var (products, skipped) = _loader.Load(path);

        var product = Assert.Single(products);
        Assert.NotNull(product.Reviews);
        Assert.Empty(product.Reviews);
        Assert.Equal(0, skipped);
    }

    [Fact]
    public void Load_MissingFile_ThrowsFileNotFoundException()
    {
        Assert.Throws<FileNotFoundException>(() => _loader.Load(_tempPath));
    }
}
