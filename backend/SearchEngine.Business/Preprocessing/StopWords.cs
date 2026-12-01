namespace SearchEngine.Business.Preprocessing;

/// <summary>
/// Aramada ayırt edici olmayan sık kelimeler.
/// Liste NORMALİZE EDİLMİŞ biçimdedir ("için" → "icin"), çünkü token'larla
/// normalizasyondan sonra karşılaştırılır.
/// Ürün açısından anlamlı kelimeler (pro, max, mini, plus, ultra, air, lite) bilinçli olarak listede yoktur.
/// </summary>
public static class StopWords
{
    public static readonly HashSet<string> All =
    [
        // Türkçe
        "ve", "ile", "bir", "bu", "su", "da", "de", "icin", "gibi", "cok", "en", "daha",
        "olan", "ama", "veya", "her", "ki", "mi", "ya", "kadar", "ise",
        // İngilizce
        "the", "and", "for", "with", "of", "to", "in", "an", "on", "by", "or"
    ];

    public static bool IsStopWord(string token) => All.Contains(token);
}
