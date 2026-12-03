using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;

namespace SearchEngine.Business.Filtering;

/// <summary>
/// Parametrik filtreleme için ürün listesinden bir kez kurulan bellek içi indeksler.
/// Kategori/marka için değer → ürün id kümesi, fiyat/puan için sıralı dizi + ikili arama kullanılır.
/// </summary>
public sealed class ParametricIndex
{
    // Kategori/marka indeksi: değer → o değere sahip ürün id'leri.
    // OrdinalIgnoreCase sayesinde "samsung" ve "Samsung" aynı anahtara düşer.
    private readonly Dictionary<string, HashSet<int>> _categories = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, HashSet<int>> _brands = new(StringComparer.OrdinalIgnoreCase);

    // Görüntüleme için her değerin ilk görülen orijinal yazımı (ör. "Kulaklık").
    private readonly Dictionary<string, string> _categoryDisplay = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _brandDisplay = new(StringComparer.OrdinalIgnoreCase);

    // Fiyat indeksi: fiyata göre artan sıralı (Price, Id) çiftleri; anahtar ve id paralel dizilerde tutulur.
    private readonly decimal[] _prices;
    private readonly int[] _priceIds;

    // Puan indeksi: puana göre artan sıralı (Rating, Id) çiftleri.
    private readonly double[] _ratings;
    private readonly int[] _ratingIds;

    public ParametricIndex(IEnumerable<Product> products)
    {
        var list = products.ToList();

        foreach (var product in list)
        {
            AddToIndex(_categories, _categoryDisplay, product.Category, product.Id);
            AddToIndex(_brands, _brandDisplay, product.Brand, product.Id);
        }

        AllIds = list.Select(product => product.Id).ToHashSet();

        // Sıralama bir kez yapılır (O(n log n)); sonraki her aralık sorgusu O(log n) + sonuç sayısıdır.
        var byPrice = list.OrderBy(product => product.Price).ToArray();
        _prices = byPrice.Select(product => product.Price).ToArray();
        _priceIds = byPrice.Select(product => product.Id).ToArray();

        var byRating = list.OrderBy(product => product.Rating).ToArray();
        _ratings = byRating.Select(product => product.Rating).ToArray();
        _ratingIds = byRating.Select(product => product.Id).ToArray();
    }

    /// <summary>Katalogdaki tüm ürün id'leri.</summary>
    public IReadOnlySet<int> AllIds { get; }

    /// <summary>Katalogdaki en düşük fiyat (boş katalogda 0).</summary>
    public decimal MinPrice => _prices.Length > 0 ? _prices[0] : 0;

    /// <summary>Katalogdaki en yüksek fiyat (boş katalogda 0).</summary>
    public decimal MaxPrice => _prices.Length > 0 ? _prices[^1] : 0;

    /// <summary>Her kategori (orijinal yazımla) ve ürün sayısı; sıralanmamış.</summary>
    public IEnumerable<FacetValue> CategoryCounts => ToFacets(_categories, _categoryDisplay);

    /// <summary>Her marka (orijinal yazımla) ve ürün sayısı; sıralanmamış.</summary>
    public IEnumerable<FacetValue> BrandCounts => ToFacets(_brands, _brandDisplay);

    /// <summary>Verilen kategorilerden herhangi birine sahip ürünler (aynı alan = VEYA, küme birleşimi).</summary>
    public HashSet<int> GetByCategories(IEnumerable<string> values) => Union(_categories, values);

    /// <summary>Verilen markalardan herhangi birine sahip ürünler (aynı alan = VEYA, küme birleşimi).</summary>
    public HashSet<int> GetByBrands(IEnumerable<string> values) => Union(_brands, values);

    /// <summary>Fiyatı [min, max] aralığında olan ürünler; null sınır uygulanmaz.</summary>
    public HashSet<int> GetByPriceRange(decimal? min, decimal? max)
    {
        // Alt sınır: fiyatı >= min olan ilk konum. Üst sınır: fiyatı > max olan ilk konum (hariç).
        var start = min is null ? 0 : LowerBound(_prices, min.Value);
        var end = max is null ? _prices.Length : UpperBound(_prices, max.Value);
        return Slice(_priceIds, start, end);
    }

    /// <summary>Puanı en az <paramref name="min"/> olan ürünler.</summary>
    public HashSet<int> GetByMinRating(double min)
    {
        // Dizi artan sıralı olduğu için puanı >= min olan ilk konumdan sona kadar her ürün eşleşir.
        var start = LowerBound(_ratings, min);
        return Slice(_ratingIds, start, _ratingIds.Length);
    }

    private static void AddToIndex(
        Dictionary<string, HashSet<int>> index, Dictionary<string, string> display, string value, int id)
    {
        if (!index.TryGetValue(value, out var ids))
        {
            index[value] = ids = [];
            display[value] = value;
        }
        ids.Add(id);
    }

    private static IEnumerable<FacetValue> ToFacets(
        Dictionary<string, HashSet<int>> index, Dictionary<string, string> display) =>
        index.Select(pair => new FacetValue(display[pair.Key], pair.Value.Count));

    private static HashSet<int> Union(Dictionary<string, HashSet<int>> index, IEnumerable<string> values)
    {
        var result = new HashSet<int>();
        foreach (var value in values)
        {
            // Bilinmeyen değer hiçbir ürün eklemez (boş küme gibi davranır).
            if (index.TryGetValue(value, out var ids))
                result.UnionWith(ids);
        }
        return result;
    }

    private static HashSet<int> Slice(int[] ids, int start, int end)
    {
        var result = new HashSet<int>();
        for (var i = start; i < end; i++)
            result.Add(ids[i]);
        return result;
    }

    /// <summary>İkili arama: <paramref name="value"/> değerinden büyük veya eşit ilk elemanın konumu.</summary>
    private static int LowerBound<T>(T[] keys, T value) where T : IComparable<T>
    {
        int low = 0, high = keys.Length;
        while (low < high)
        {
            var mid = low + (high - low) / 2;
            if (keys[mid].CompareTo(value) < 0)
                low = mid + 1; // Ortadaki eleman küçük: aranan konum sağ yarıda.
            else
                high = mid;    // Ortadaki eleman >= value: aranan konum mid veya solunda.
        }
        return low;
    }

    /// <summary>İkili arama: <paramref name="value"/> değerinden kesin büyük ilk elemanın konumu.</summary>
    private static int UpperBound<T>(T[] keys, T value) where T : IComparable<T>
    {
        int low = 0, high = keys.Length;
        while (low < high)
        {
            var mid = low + (high - low) / 2;
            if (keys[mid].CompareTo(value) <= 0)
                low = mid + 1;
            else
                high = mid;
        }
        return low;
    }
}
