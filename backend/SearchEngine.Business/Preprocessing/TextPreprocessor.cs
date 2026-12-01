using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Preprocessing;

/// <summary>
/// Ön işleme hattı: Normalize → Tokenize → stop-word çıkarma.
/// Hem indeksleme hem sorgu tarafı aynı hattı kullanır; böylece terimler birebir eşleşir.
/// </summary>
public class TextPreprocessor : ITextPreprocessor
{
    public PreprocessingResult Process(string? text)
    {
        // 1) Normalize: küçük harf, Türkçe karakter katlama, noktalama temizliği.
        var normalized = TextNormalizer.Normalize(text);

        // 2) Tokenize: boşluktan böl, sayı+birim birleştir, tireli terimleri parçala.
        var rawTokens = Tokenizer.Tokenize(normalized);

        // 3) Stop-word'leri ayır: kalanlar terim, çıkarılanlar inceleme için saklanır.
        var tokens = new List<string>();
        var removed = new List<string>();
        foreach (var token in rawTokens)
        {
            if (StopWords.IsStopWord(token))
                removed.Add(token);
            else
                tokens.Add(token);
        }

        return new PreprocessingResult
        {
            Original = text ?? string.Empty,
            Normalized = normalized,
            Tokens = tokens,
            RemovedStopWords = removed
        };
    }

    public IReadOnlyList<string> GetTerms(string? text) => Process(text).Tokens;
}
