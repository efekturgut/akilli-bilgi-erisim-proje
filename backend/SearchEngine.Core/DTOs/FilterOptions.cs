namespace SearchEngine.Core.DTOs;

/// <summary>Arayüzdeki filtre seçenekleri: kategori/marka değerleri ve katalogdaki fiyat aralığı.</summary>
public class FilterOptions
{
    /// <summary>Katalogdaki kategoriler ve her birindeki ürün sayısı.</summary>
    public IReadOnlyList<FacetValue> Categories { get; init; } = [];

    /// <summary>Katalogdaki markalar ve her birindeki ürün sayısı.</summary>
    public IReadOnlyList<FacetValue> Brands { get; init; } = [];

    /// <summary>Katalogdaki en düşük ürün fiyatı.</summary>
    public decimal MinPrice { get; init; }

    /// <summary>Katalogdaki en yüksek ürün fiyatı.</summary>
    public decimal MaxPrice { get; init; }
}

/// <summary>Bir filtre değeri (ör. "Telefon") ve bu değere sahip ürün sayısı.</summary>
public record FacetValue(string Value, int Count);
