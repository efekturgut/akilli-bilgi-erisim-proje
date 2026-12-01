namespace SearchEngine.Core.DTOs;

/// <summary>
/// Bir metnin ön işleme adımlarının ayrıntılı çıktısı (inceleme ekranı için).
/// </summary>
public class PreprocessingResult
{
    /// <summary>Ham girdi metni.</summary>
    public string Original { get; init; } = string.Empty;

    /// <summary>Normalleştirilmiş metin (küçük harf, Türkçe katlama, noktalama temizliği).</summary>
    public string Normalized { get; init; } = string.Empty;

    /// <summary>Stop-word'ler çıkarıldıktan sonra kalan terimler.</summary>
    public IReadOnlyList<string> Tokens { get; init; } = [];

    /// <summary>Metinden çıkarılan stop-word'ler (geçtiği sırayla).</summary>
    public IReadOnlyList<string> RemovedStopWords { get; init; } = [];

    /// <summary>Kalan terim sayısı.</summary>
    public int TokenCount => Tokens.Count;
}
