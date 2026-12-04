using SearchEngine.Business.Indexing;
using SearchEngine.Core.Entities;
using Xunit;

namespace SearchEngine.Tests;

public class InvertedIndexTests
{
    private readonly InvertedIndex _index = new();

    [Fact]
    public void Add_RepeatedTerm_CreatesOnePostingWithFrequencyTwo()
    {
        _index.Add(1, ["iphone", "iphone"]);

        Assert.Equal(new Posting(1, 2), Assert.Single(_index.GetPostings("iphone")));
    }

    [Fact]
    public void GetPostings_ProductsAddedInIdOrder_ReturnsSortedPostings()
    {
        _index.Add(2, ["kilif"]);
        _index.Add(5, ["kilif"]);
        _index.Add(9, ["kilif"]);

        Assert.Equal([2, 5, 9], _index.GetPostings("kilif").Select(posting => posting.ProductId));
    }

    [Fact]
    public void Lookup_UnknownTerm_ReturnsEmptyPostingsAndZeroFrequency()
    {
        _index.Add(1, ["iphone"]);

        Assert.Empty(_index.GetPostings("samsung"));
        Assert.Equal(0, _index.GetDocumentFrequency("samsung"));
    }

    [Fact]
    public void Add_CountsDistinctTermsAndProductPostings()
    {
        _index.Add(1, ["iphone", "iphone", "kilif"]);
        _index.Add(2, ["iphone"]);

        Assert.Equal(2, _index.TermCount);
        Assert.Equal(3, _index.TotalPostings);
    }
}
