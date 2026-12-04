using SearchEngine.Core.Common;

namespace SearchEngine.Business.Analytics;

/// <summary>Precision deneyinde karşılaştırılan sabit bölge ağırlığı kombinasyonları.</summary>
public static class WeightCombinations
{
    public static IReadOnlyList<WeightCombination> All { get; } = Validate(
    [
        new("Varsayılan", "Projenin varsayılan ağırlıkları", ZoneWeights.Default),
        new("Eşit", "Tüm bölgeler eşit ağırlıkta", new ZoneWeights(0.25, 0.25, 0.25, 0.25)),
        new("Sadece başlık", "Yalnızca başlık bölgesi dikkate alınır", new ZoneWeights(1, 0, 0, 0)),
        new("Başlık+Marka", "Başlık ve marka eşit ağırlıkta, diğerleri yok sayılır", new ZoneWeights(0.5, 0.5, 0, 0)),
        new("Marka ağırlıklı", "Marka bölgesi öne çıkarılır", new ZoneWeights(0.2, 0.6, 0.1, 0.1)),
        new("Açıklama ağırlıklı", "Açıklama bölgesi öne çıkarılır", new ZoneWeights(0.2, 0.1, 0.6, 0.1)),
        new("Yorum ağırlıklı", "Kullanıcı yorumları öne çıkarılır", new ZoneWeights(0.1, 0.1, 0.1, 0.7)),
        new("Yorumsuz", "Yorum bölgesi yok sayılır", new ZoneWeights(0.45, 0.35, 0.2, 0))
    ]);

    // Geçersiz bir kombinasyon deney sırasında değil, sınıf ilk kullanıldığında hata versin.
    private static IReadOnlyList<WeightCombination> Validate(IReadOnlyList<WeightCombination> combinations)
    {
        foreach (var combination in combinations)
        {
            if (!combination.Weights.TryValidate(out var error))
                throw new InvalidOperationException($"'{combination.Name}' kombinasyonu geçersiz: {error}");
        }

        return combinations;
    }
}
