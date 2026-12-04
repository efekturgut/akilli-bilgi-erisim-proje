using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;

namespace SearchEngine.Core.Interfaces;

/// <summary>Bölge bazlı ters indekse ve istatistiklerine erişim sözleşmesi.</summary>
public interface IZoneIndexService
{
    /// <summary>Ön işlenmiş terimin kayıtlarını döndürür. Terim indekste yoksa boş liste döndürür.</summary>
    IReadOnlyList<Posting> GetPostings(Zone zone, string term);

    /// <summary>Ön işlenmiş terimin ilgili bölgede geçtiği farklı ürün sayısını döndürür.</summary>
    int GetDocumentFrequency(Zone zone, string term);

    /// <summary>İnceleme ekranı için isteğe bağlı önekle eşleşen en fazla <paramref name="take"/> terim döndürür.</summary>
    IReadOnlyList<string> GetTerms(Zone zone, string? prefix, int take);

    /// <summary>Bölge istatistiklerini ve en fazla <paramref name="topTermCount"/> yaygın terimi döndürür.</summary>
    ZoneIndexStatistics GetStatistics(Zone zone, int topTermCount);
}
