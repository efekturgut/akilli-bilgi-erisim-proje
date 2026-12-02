using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Filtering;

/// <summary>
/// Parametrik filtre servisi. Her aktif kriter için indeksten bir ürün id kümesi alır
/// ve bu kümeleri kesiştirir (farklı alanlar = VE).
/// </summary>
public sealed class ProductFilterService : IProductFilterService
{
    private readonly ParametricIndex _index;

    public ProductFilterService(IProductRepository repository)
    {
        _index = new ParametricIndex(repository.GetAll());
    }

    public IReadOnlySet<int> GetMatchingProductIds(ProductFilter filter)
    {
        if (!filter.TryValidate(out var error))
            throw new ArgumentException(error, nameof(filter));

        if (filter.IsEmpty)
            return _index.AllIds;

        // Aktif her kriter kendi alanındaki eşleşmeleri bir küme olarak verir.
        var sets = new List<HashSet<int>>();
        if (filter.Categories is { Count: > 0 })
            sets.Add(_index.GetByCategories(filter.Categories));
        if (filter.Brands is { Count: > 0 })
            sets.Add(_index.GetByBrands(filter.Brands));
        if (filter.MinPrice is not null || filter.MaxPrice is not null)
            sets.Add(_index.GetByPriceRange(filter.MinPrice, filter.MaxPrice));
        if (filter.MinRating is not null)
            sets.Add(_index.GetByMinRating(filter.MinRating.Value));

        // Kesişime en küçük kümeden başlanır: sonuç hiçbir zaman bu kümeden büyük olamaz,
        // böylece her adımda daha az eleman kontrol edilir.
        sets.Sort((a, b) => a.Count.CompareTo(b.Count));
        var result = sets[0];
        for (var i = 1; i < sets.Count && result.Count > 0; i++)
            result.IntersectWith(sets[i]);

        return result;
    }

    public FilterOptions GetOptions() => new()
    {
        Categories = SortFacets(_index.CategoryCounts),
        Brands = SortFacets(_index.BrandCounts),
        MinPrice = _index.MinPrice,
        MaxPrice = _index.MaxPrice
    };

    // Ürün sayısına göre azalan; eşitlikte alfabetik.
    private static IReadOnlyList<FacetValue> SortFacets(IEnumerable<FacetValue> facets) =>
        facets.OrderByDescending(facet => facet.Count)
            .ThenBy(facet => facet.Value, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
}
