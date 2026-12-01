using SearchEngine.Core.Entities;

namespace SearchEngine.Business.Indexing;

/// <summary>Tek bir bölgenin terimlerini ilgili ürün kayıtlarıyla eşler.</summary>
public sealed class InvertedIndex
{
    private readonly Dictionary<string, List<Posting>> _postingsByTerm = new(StringComparer.Ordinal);

    public IEnumerable<string> Terms => _postingsByTerm.Keys.Order(StringComparer.Ordinal);
    public int TermCount => _postingsByTerm.Count;
    public int TotalPostings { get; private set; }

    public void Add(int productId, IEnumerable<string> terms)
    {
        // Aynı üründeki tekrarlar tek kayıtta terim frekansı olarak tutulur.
        var frequencies = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var term in terms)
        {
            frequencies[term] = frequencies.GetValueOrDefault(term) + 1;
        }

        foreach (var (term, frequency) in frequencies)
        {
            if (!_postingsByTerm.TryGetValue(term, out var postings))
            {
                postings = [];
                _postingsByTerm.Add(term, postings);
            }

            // Ürünler Id sırasıyla eklendiğinden kayıt listesi ProductId'ye göre sıralı kalır.
            postings.Add(new Posting(productId, frequency));
        }

        TotalPostings += frequencies.Count;
    }

    public IReadOnlyList<Posting> GetPostings(string term) =>
        _postingsByTerm.TryGetValue(term, out var postings) ? postings.AsReadOnly() : [];

    public int GetDocumentFrequency(string term) =>
        _postingsByTerm.TryGetValue(term, out var postings) ? postings.Count : 0;
}
