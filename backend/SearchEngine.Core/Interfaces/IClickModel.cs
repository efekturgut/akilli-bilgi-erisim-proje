namespace SearchEngine.Core.Interfaces;

/// <summary>Tahmini tıklama özeti; en az bir tık hesabında tıklama olayları bağımsız varsayılır.
/// Alanlar sırasıyla en az bir tık olasılığı, olasılıkların toplamı ve ilk sonucun tık olasılığıdır.</summary>
public record ClickEstimate(double EstimatedCtr, double ExpectedClicks, double FirstResultCtr);

/// <summary>Sıra ve ikili alakalılık varsayımlarıyla tahmini tıklama olasılıklarını hesaplayan sözleşme.
/// Gerçek tıklama verisi kullanılmaz; değerlendirme model parametrelerindeki derinlikle sınırlıdır.</summary>
public interface IClickModel
{
    /// <summary>1'den başlayan sıra için inceleme olasılığı: θ(r) = 1 / log2(r + 1).</summary>
    double ExaminationProbability(int rank);

    /// <summary>Tahmini tık olasılığı: θ(r) × α(alakalılık).</summary>
    double ClickProbability(int rank, bool relevant);

    /// <summary>İlk Depth sonuç için tahmin üretir; boş listede tüm değerler sıfırdır.</summary>
    ClickEstimate Estimate(IReadOnlyList<int> rankedIds, IReadOnlySet<int> relevant);
}
