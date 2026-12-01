namespace SearchEngine.Core.Entities;

/// <summary>
/// Katalogdaki tek bir ürün. Title, Brand, Description ve Reviews alanları
/// arama motorunda ayrı bölgeler (zone) olarak indekslenir; Category, Price ve
/// Rating ise parametrik filtrelemede kullanılır.
/// </summary>
public class Product
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Brand { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public decimal Price { get; init; }
    public double Rating { get; init; }

    /// <summary>Ürüne ait kullanıcı yorumları (Review bölgesi).</summary>
    public IReadOnlyList<string> Reviews { get; init; } = [];
}
