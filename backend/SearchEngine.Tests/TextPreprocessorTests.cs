using SearchEngine.Business.Preprocessing;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>TextPreprocessor: normalleştirme + tokenizasyon + stop-word çıkarma hattının testleri.</summary>
public class TextPreprocessorTests
{
    private readonly TextPreprocessor _preprocessor = new();

    [Fact]
    public void Process_RemovesStopWords_AndKeepsContentTerms()
    {
        var result = _preprocessor.Process("Samsung Galaxy S24 için çok şık ve dayanıklı kılıf");

        Assert.Equal(["samsung", "galaxy", "s24", "sik", "dayanikli", "kilif"], result.Tokens);
        Assert.Equal(["icin", "cok", "ve"], result.RemovedStopWords);
    }

    [Fact]
    public void GetTerms_KeepsProductQualifiers()
    {
        var terms = _preprocessor.GetTerms("iPhone 15 Pro Max");

        // "pro" ve "max" ürün varyantını belirttiği için stop-word sayılmamalı.
        Assert.Contains("pro", terms);
        Assert.Contains("max", terms);
    }

    [Theory]
    [InlineData("KILIF")]
    [InlineData("kılıf")]
    public void GetTerms_ProductTextAndQueryProduceSameTerm(string text)
    {
        // Ürün metni ve kullanıcı sorgusu aynı hattan geçtiği için aynı terime iner.
        Assert.Equal(["kilif"], _preprocessor.GetTerms(text));
    }
}
