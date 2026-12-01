using System.Text.Json;
using SearchEngine.Core.Entities;

namespace SearchEngine.DataAccess.Loaders;

/// <summary>
/// Ürün kataloğunu JSON dosyasından okur ve temel veri doğrulaması yapar.
/// </summary>
public class JsonProductLoader
{
    // JSON'daki "id", "title" gibi küçük harfli alanlar Product'ın PascalCase özelliklerine eşlenir.
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Dosyayı okur; geçersiz ürünleri atlar ve geçerli ürünlerle birlikte atlanan sayısını döndürür.
    /// </summary>
    /// <exception cref="FileNotFoundException">Dosya bulunamazsa.</exception>
    /// <exception cref="InvalidDataException">Aynı Id birden fazla üründe geçiyorsa.</exception>
    public (IReadOnlyList<Product> Products, int SkippedCount) Load(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Ürün veri dosyası bulunamadı: {Path.GetFullPath(filePath)}", filePath);

        using var stream = File.OpenRead(filePath);
        var items = JsonSerializer.Deserialize<List<Product?>>(stream, Options) ?? [];

        var products = new List<Product>();
        var seenIds = new HashSet<int>();
        var skipped = 0;

        foreach (var item in items)
        {
            var product = item is null ? null : NormalizeReviews(item);

            if (product is null || !IsValid(product))
            {
                skipped++;
                continue;
            }

            // Tekrar eden Id veri setinde ciddi bir hatadır; sessizce atlamak yerine yüklemeyi durdur.
            if (!seenIds.Add(product.Id))
                throw new InvalidDataException($"Tekrar eden ürün Id'si: {product.Id} ({filePath})");

            products.Add(product);
        }

        return (products, skipped);
    }

    /// <summary>
    /// "reviews" eksikse varsayılan boş liste kalır; açıkça null ise deserializer null atar.
    /// Product init-only olduğu için null durumunda Reviews boş listeyle yeni bir kopya oluşturulur.
    /// </summary>
    private static Product NormalizeReviews(Product p) =>
        p.Reviews is not null ? p : new Product
        {
            Id = p.Id,
            Title = p.Title,
            Brand = p.Brand,
            Description = p.Description,
            Category = p.Category,
            Price = p.Price,
            Rating = p.Rating,
            Reviews = []
        };

    /// <summary>Zorunlu metin alanları dolu, fiyat negatif değil ve puan 0-5 aralığında olmalı.</summary>
    private static bool IsValid(Product p) =>
        !string.IsNullOrWhiteSpace(p.Title) &&
        !string.IsNullOrWhiteSpace(p.Brand) &&
        !string.IsNullOrWhiteSpace(p.Category) &&
        p.Price >= 0 &&
        p.Rating is >= 0 and <= 5;
}
