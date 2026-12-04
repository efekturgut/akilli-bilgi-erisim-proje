using SearchEngine.Business.Preprocessing;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>TextNormalizer: küçük harf, Türkçe katlama ve noktalama temizliği testleri.</summary>
public class TextNormalizerTests
{
    [Theory]
    [InlineData("İNTEL IPS", "intel ips")]                                  // Türkçe I/İ tuzağı
    [InlineData("Kulaklık Şarj Göz Üç Çanta", "kulaklik sarj goz uc canta")] // Türkçe karakter katlama
    [InlineData("i5-14400F, 6.7 inç; M.2!", "i5-14400f 6.7 inc m.2")]        // model no / ondalık korunur
    [InlineData(null, "")]
    [InlineData("   ", "")]
    public void Normalize_ReturnsExpected(string? input, string expected)
    {
        Assert.Equal(expected, TextNormalizer.Normalize(input));
    }
}
