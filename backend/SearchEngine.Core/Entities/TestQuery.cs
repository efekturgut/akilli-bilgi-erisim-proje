namespace SearchEngine.Core.Entities;

/// <summary>
/// Precision deneyinde kullanılan test sorgusu ve bu sorgu için alakalı kabul edilen ürünler.
/// </summary>
public class TestQuery
{
    public string Id { get; init; } = string.Empty;
    public string Query { get; init; } = string.Empty;

    /// <summary>Sorguyu yazan kullanıcının niyeti.</summary>
    public string Intent { get; init; } = string.Empty;

    /// <summary>Bir ürünün bu sorgu için neden alakalı sayıldığını açıklayan kural.</summary>
    public string RelevanceRule { get; init; } = string.Empty;

    public IReadOnlySet<int> RelevantProductIds { get; init; } = new HashSet<int>();
}
