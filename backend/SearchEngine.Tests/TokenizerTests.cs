using SearchEngine.Business.Preprocessing;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>Tokenizer: sayı-birim birleştirme, tireli terim parçalama ve tek harf atma testleri.</summary>
public class TokenizerTests
{
    [Theory]
    [InlineData("128 gb", new[] { "128gb" })]                              // sayı + birim birleşir
    [InlineData("16gb", new[] { "16gb" })]
    [InlineData("1.5 tb", new[] { "1.5tb" })]                              // ondalıklı sayı + birim
    [InlineData("wh-1000xm5", new[] { "wh-1000xm5", "wh", "1000xm5" })]    // bütün + parçalar
    [InlineData("a b 5", new[] { "5" })]                                   // tek harfler atılır, rakam kalır
    public void Tokenize_ReturnsExpected(string input, string[] expected)
    {
        Assert.Equal(expected, Tokenizer.Tokenize(input));
    }
}
