using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Fiyat, kategori, marka ve puana göre parametrik filtreleme sözleşmesi.</summary>
public interface IProductFilterService
{
    /// <summary>Filtreye uyan ürün kimliklerini döndürür. Boş filtre tüm ürünleri döndürür.</summary>
    IReadOnlySet<int> GetMatchingProductIds(ProductFilter filter);

    /// <summary>Arayüzde gösterilecek filtre seçeneklerini döndürür.</summary>
    FilterOptions GetOptions();
}
