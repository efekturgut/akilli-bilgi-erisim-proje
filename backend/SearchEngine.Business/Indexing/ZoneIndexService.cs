using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Business.Indexing;

/// <summary>Ürün kataloğundan bölge indekslerini bir kez kurar ve sorgulara açar.</summary>
public sealed class ZoneIndexService : IZoneIndexService
{
    private readonly Dictionary<Zone, InvertedIndex> _indexes = new()
    {
        [Zone.Title] = new(),
        [Zone.Brand] = new(),
        [Zone.Description] = new(),
        [Zone.Review] = new()
    };

    public ZoneIndexService(IProductRepository repository, ITextPreprocessor preprocessor)
    {
        foreach (var product in repository.GetAll().OrderBy(product => product.Id))
        {
            _indexes[Zone.Title].Add(product.Id, preprocessor.GetTerms(product.Title));
            _indexes[Zone.Brand].Add(product.Id, preprocessor.GetTerms(product.Brand));
            _indexes[Zone.Description].Add(product.Id, preprocessor.GetTerms(product.Description));

            // Yorumlar ayrı işlenir, terim frekansları ürün düzeyinde birleştirilir.
            _indexes[Zone.Review].Add(product.Id, product.Reviews.SelectMany(preprocessor.GetTerms));
        }
    }

    public IReadOnlyList<Posting> GetPostings(Zone zone, string term) =>
        _indexes[zone].GetPostings(term);

    public int GetDocumentFrequency(Zone zone, string term) =>
        _indexes[zone].GetDocumentFrequency(term);

    public IReadOnlyList<string> GetTerms(Zone zone, string? prefix, int take)
    {
        var terms = _indexes[zone].Terms;
        if (!string.IsNullOrEmpty(prefix))
        {
            terms = terms.Where(term => term.StartsWith(prefix, StringComparison.Ordinal));
        }

        return terms.Take(Math.Clamp(take, 1, 200)).ToArray();
    }

    public ZoneIndexStatistics GetStatistics(Zone zone, int topTermCount)
    {
        var index = _indexes[zone];

        // Kararlı sıralama, aynı belge frekansına sahip terimlerin alfabetik sırasını korur.
        var topTerms = index.Terms
            .Select(term => new TermFrequencyInfo(term, index.GetDocumentFrequency(term)))
            .OrderByDescending(term => term.DocumentFrequency)
            .Take(topTermCount)
            .ToArray();

        return new ZoneIndexStatistics
        {
            Zone = zone,
            TermCount = index.TermCount,
            TotalPostings = index.TotalPostings,
            AveragePostingsLength = index.TermCount == 0 ? 0 : (double)index.TotalPostings / index.TermCount,
            TopTerms = topTerms
        };
    }
}
