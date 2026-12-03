using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Arama sorgusunu, isteğe bağlı filtre ve ağırlıkları, eşleştirme modunu ve sayfa bilgilerini taşır.</summary>
public class SearchRequest
{
    public string Query { get; init; } = string.Empty;
    public ProductFilter? Filter { get; init; }
    public ZoneWeights? Weights { get; init; }
    public ZoneMatchMode Mode { get; init; } = ZoneMatchMode.Proportional;
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
