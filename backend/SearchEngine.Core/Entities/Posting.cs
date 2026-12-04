namespace SearchEngine.Core.Entities;

/// <summary>Bir ürünün kimliği ve bir terimin ilgili bölgede kaç kez geçtiği.</summary>
public record Posting(int ProductId, int TermFrequency);
