namespace SearchEngine.Core.Common;

/// <summary>Tahmini tıklama modeli: P(tık, r) = θ(r) × α(alakalılık), θ(r) = 1 / log2(r + 1).
/// Sıra 1'den başlar; çekicilik değerleri gerçek tıklama verisi yerine varsayılır.</summary>
public record ClickModelParameters(
    double RelevantAttractiveness = 0.7,
    double NonRelevantAttractiveness = 0.1,
    int Depth = 10)
{
    public static ClickModelParameters Default { get; } = new();

    public bool TryValidate(out string? error)
    {
        // Aralık deseni NaN ve sonsuz değerleri de reddeder.
        if (RelevantAttractiveness is not (>= 0 and <= 1))
        {
            error = "Alakalı ürün çekiciliği 0 ile 1 arasında olmalıdır.";
            return false;
        }

        if (NonRelevantAttractiveness is not (>= 0 and <= 1))
        {
            error = "Alakasız ürün çekiciliği 0 ile 1 arasında olmalıdır.";
            return false;
        }

        if (Depth is < 1 or > 100)
        {
            error = "Değerlendirme derinliği 1 ile 100 arasında olmalıdır.";
            return false;
        }

        error = null;
        return true;
    }
}
