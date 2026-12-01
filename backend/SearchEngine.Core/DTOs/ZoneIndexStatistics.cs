using SearchEngine.Core.Common;

namespace SearchEngine.Core.DTOs;

/// <summary>Bir bölgenin ters indeksine ait terim ve kayıt istatistikleri.</summary>
public class ZoneIndexStatistics
{
    /// <summary>İstatistiklerin ait olduğu bölge.</summary>
    public Zone Zone { get; init; }

    /// <summary>Bölgedeki farklı terim sayısı.</summary>
    public int TermCount { get; init; }

    /// <summary>Tüm terimlerin kayıt listelerindeki toplam kayıt sayısı.</summary>
    public int TotalPostings { get; init; }

    /// <summary>Terim başına ortalama kayıt sayısı.</summary>
    public double AveragePostingsLength { get; init; }

    /// <summary>En çok üründe geçen terimler ve belge frekansları.</summary>
    public IReadOnlyList<TermFrequencyInfo> TopTerms { get; init; } = [];
}

/// <summary>Bir terim ve o terimin ilgili bölgede geçtiği farklı ürün sayısı.</summary>
public record TermFrequencyInfo(string Term, int DocumentFrequency);
