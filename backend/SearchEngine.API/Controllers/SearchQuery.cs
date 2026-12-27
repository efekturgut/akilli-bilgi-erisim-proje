using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;

namespace SearchEngine.API.Controllers;

/// <summary>Arama uç noktasının sorgu parametrelerini servis isteğine dönüştürür.</summary>
public sealed class SearchQuery
{
    [FromQuery(Name = "q")]
    public string? Query { get; init; }

    [FromQuery(Name = "page")]
    public int Page { get; init; } = 1;

    [FromQuery(Name = "pageSize")]
    public int PageSize { get; init; } = 20;

    [FromQuery(Name = "mode")]
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Mode { get; init; }

    [FromQuery(Name = "wTitle")]
    public double? TitleWeight { get; init; }

    [FromQuery(Name = "wBrand")]
    public double? BrandWeight { get; init; }

    [FromQuery(Name = "wDescription")]
    public double? DescriptionWeight { get; init; }

    [FromQuery(Name = "wReview")]
    public double? ReviewWeight { get; init; }

    [FromQuery(Name = "category")]
    public string[]? Categories { get; init; }

    [FromQuery(Name = "brand")]
    public string[]? Brands { get; init; }

    [FromQuery(Name = "minPrice")]
    public decimal? MinPrice { get; init; }

    [FromQuery(Name = "maxPrice")]
    public decimal? MaxPrice { get; init; }

    [FromQuery(Name = "minRating")]
    public double? MinRating { get; init; }

    public SearchRequest? ToSearchRequest(out string? error)
    {
        // Enum.TryParse "1" ve tanımsız "2" gibi sayıları da kabul ettiği için mod adını ayrıca denetle.
        var mode = ZoneMatchMode.Proportional;
        if (Mode is not null
            && (!Enum.TryParse(Mode, ignoreCase: true, out mode)
                || !Enum.IsDefined(mode)
                || !string.Equals(Mode, mode.ToString(), StringComparison.OrdinalIgnoreCase)))
        {
            error = "Eşleşme modu Proportional veya Boolean olmalıdır.";
            return null;
        }

        ZoneWeights? weights = null;
        if (TitleWeight is double title && BrandWeight is double brand
            && DescriptionWeight is double description && ReviewWeight is double review)
        {
            weights = new ZoneWeights(title, brand, description, review);
        }
        else if (TitleWeight is not null || BrandWeight is not null
            || DescriptionWeight is not null || ReviewWeight is not null)
        {
            error = "Dört bölge ağırlığı birlikte gönderilmelidir";
            return null;
        }

        var filter = new ProductFilter
        {
            Categories = Categories?.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray(),
            Brands = Brands?.Where(value => !string.IsNullOrWhiteSpace(value)).ToArray(),
            MinPrice = MinPrice,
            MaxPrice = MaxPrice,
            MinRating = MinRating
        };

        error = null;
        return new SearchRequest
        {
            Query = Query ?? string.Empty,
            Page = Page,
            PageSize = PageSize,
            Mode = mode,
            Weights = weights,
            Filter = filter.IsEmpty ? null : filter
        };
    }
}
