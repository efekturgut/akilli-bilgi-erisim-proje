namespace SearchEngine.Core.DTOs;

/// <summary>
/// Parametrik filtre kriterleri. Boş bırakılan (null veya boş liste) alanlar uygulanmaz.
/// Aynı alan içindeki değerler VEYA ile birleşir (ör. Kategori: Telefon VEYA Kulaklık);
/// farklı alanlar ise VE ile birleşir (ör. Kategori eşleşir VE fiyat aralıktadır VE puan yeterlidir).
/// </summary>
public class ProductFilter
{
    /// <summary>En düşük fiyat (dahil).</summary>
    public decimal? MinPrice { get; init; }

    /// <summary>En yüksek fiyat (dahil).</summary>
    public decimal? MaxPrice { get; init; }

    /// <summary>Kabul edilen kategoriler; değerler kendi aralarında VEYA ile birleşir.</summary>
    public IReadOnlyList<string>? Categories { get; init; }

    /// <summary>Kabul edilen markalar; değerler kendi aralarında VEYA ile birleşir.</summary>
    public IReadOnlyList<string>? Brands { get; init; }

    /// <summary>En düşük ürün puanı (dahil, 0-5 arası).</summary>
    public double? MinRating { get; init; }

    /// <summary>Hiçbir kriter belirtilmemişse true; bu durumda tüm ürünler eşleşir.</summary>
    public bool IsEmpty =>
        MinPrice is null && MaxPrice is null && MinRating is null
        && (Categories is null || Categories.Count == 0)
        && (Brands is null || Brands.Count == 0);

    /// <summary>Kriterlerin tutarlılığını denetler. Geçersizse false ve Türkçe hata mesajı döndürür.</summary>
    public bool TryValidate(out string? error)
    {
        if (MinPrice < 0)
            error = "En düşük fiyat negatif olamaz.";
        else if (MaxPrice < 0)
            error = "En yüksek fiyat negatif olamaz.";
        else if (MinPrice > MaxPrice) // İkisi de doluysa karşılaştırılır; biri null ise false döner.
            error = "En düşük fiyat, en yüksek fiyattan büyük olamaz.";
        else if (MinRating is not (null or (>= 0 and <= 5))) // Bu desen NaN değerini de reddeder.
            error = "En düşük puan 0 ile 5 arasında olmalıdır.";
        else
            error = null;

        return error is null;
    }
}
