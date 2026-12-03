using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Ürün aramasını ve sayfalanmış sonuçlarını tanımlayan sözleşme.</summary>
public interface ISearchService
{
    /// <summary>
    /// Sorguyu ön işler, ürünleri skorlar, skorlanan ürünlerle filtreye uyan ürünlerin kesişimini alır
    /// ve sonuçları sayfalar. Aramanın toplam süresini ölçer.
    /// </summary>
    SearchResult Search(SearchRequest request);
}
