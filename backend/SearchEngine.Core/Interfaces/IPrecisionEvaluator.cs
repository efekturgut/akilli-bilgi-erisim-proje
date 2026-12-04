using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Ağırlık kombinasyonlarının test sorguları üzerindeki Precision@k başarısını ölçen sözleşme.</summary>
public interface IPrecisionEvaluator
{
    /// <summary>
    /// P@k = ilk k sonuçtaki alakalı ürün sayısı / k.
    /// k'dan az sonuç dönerse payda yine k'dır; eksik sonuçlar alakasız sayılır.
    /// </summary>
    double PrecisionAtK(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant, int k);

    /// <summary>
    /// Tüm test sorgularını verilen kombinasyon ve modla sıralayıp sorgu bazlı P@5, P@10
    /// ve bunların ortalamalarını döndürür.
    /// </summary>
    CombinationPrecision Evaluate(WeightCombination combination, ZoneMatchMode mode);
}
