using SearchEngine.Core.DTOs;

namespace SearchEngine.Core.Interfaces;

/// <summary>Metin ön işleme sözleşmesi (Business katmanında uygulanır).</summary>
public interface ITextPreprocessor
{
    /// <summary>Ayrıntılı ön işleme çıktısı (normalize metin, terimler, çıkarılan stop-word'ler).</summary>
    PreprocessingResult Process(string? text);

    /// <summary>İndeksleme ve sorgu için yalnızca terim listesi.</summary>
    IReadOnlyList<string> GetTerms(string? text);
}
