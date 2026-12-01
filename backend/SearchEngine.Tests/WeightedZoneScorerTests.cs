using SearchEngine.Business.Indexing;
using SearchEngine.Business.Preprocessing;
using SearchEngine.Business.Ranking;
using SearchEngine.Core.Common;
using SearchEngine.Core.Entities;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

public class WeightedZoneScorerTests
{
    private readonly WeightedZoneScorer _scorer;

    public WeightedZoneScorerTests()
    {
        var repository = new FakeProductRepository(
        [
            new Product { Id = 1, Title = "Samsung Galaxy S24", Brand = "Samsung", Rating = 4.5 },
            new Product
            {
                Id = 2, Title = "Xiaomi Redmi Note 13", Brand = "Xiaomi", Rating = 4.0,
                Reviews = ["Samsung'dan geçtim"]
            },
            new Product { Id = 3, Title = "Spigen Samsung Galaxy S24 Kılıf", Brand = "Spigen", Rating = 4.2 },
            new Product { Id = 4, Title = "Samsung Galaxy A55", Brand = "Samsung", Rating = 4.5 }
        ]);
        _scorer = new WeightedZoneScorer(new ZoneIndexService(repository, new TextPreprocessor()), repository);
    }

    [Fact]
    public void Score_WithDefaultWeights_ReturnsExpectedScoresInOrder()
    {
        var results = _scorer.Score(["samsung"], ZoneWeights.Default, ZoneMatchMode.Proportional);

        Assert.Equal([(1, 0.7), (4, 0.7), (3, 0.4), (2, 0.1)],
            results.Select(result => (result.ProductId, result.Score)));
    }

    [Fact]
    public void Score_BreaksTiesByRatingThenProductId()
    {
        // İlk terimle P4 önce aday olur, ancak eşit skor ve puanda P1 öne geçer.
        var results = _scorer.Score(["a55", "s24"], ZoneWeights.Default, ZoneMatchMode.Proportional);

        Assert.Equal([1, 4, 3], results.Select(result => result.ProductId));
    }

    [Fact]
    public void Score_Boolean_RequiresAllTermsAndReturnsAllZoneScores()
    {
        var result = Assert.Single(_scorer.Score(["samsung", "kilif"], ZoneWeights.Default, ZoneMatchMode.Boolean));

        Assert.Equal(3, result.ProductId);
        Assert.Equal(0.4, result.Score);
        Assert.Equal([1.0, 0.0, 0.0, 0.0], Enum.GetValues<Zone>().Select(zone => result.ZoneScores[zone]));
        Assert.Equal(["samsung", "kilif"], result.MatchedTerms[Zone.Title]);
    }

    [Fact]
    public void Score_Proportional_GivesPartialCreditForOneOfTwoTerms()
    {
        var results = _scorer.Score(["samsung", "kilif"], ZoneWeights.Default, ZoneMatchMode.Proportional);
        var product = Assert.Single(results, result => result.ProductId == 1);

        Assert.Equal(0.5, product.ZoneScores[Zone.Title]);
    }

    [Fact]
    public void Score_WithReviewOnlyWeight_ReturnsOnlyTheReviewMatch()
    {
        var result = Assert.Single(_scorer.Score(["samsung"], new ZoneWeights(0, 0, 0, 1), ZoneMatchMode.Proportional));

        Assert.Equal(2, result.ProductId);
        Assert.Equal(1.0, result.Score);
    }

    [Fact]
    public void Score_WithInvalidWeights_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>("weights", () =>
            _scorer.Score(["samsung"], new ZoneWeights(0.5, 0.5, 0.5, 0), ZoneMatchMode.Proportional));
    }

    [Fact]
    public void Score_WithEmptyQuery_ReturnsEmptyList()
    {
        Assert.Empty(_scorer.Score([], ZoneWeights.Default, ZoneMatchMode.Proportional));
    }

    [Fact]
    public void Score_WithDuplicateTerms_MatchesTheSingleTermQuery()
    {
        var single = _scorer.Score(["samsung"], ZoneWeights.Default, ZoneMatchMode.Proportional);
        var repeated = _scorer.Score(["samsung", "samsung"], ZoneWeights.Default, ZoneMatchMode.Proportional);

        Assert.Equal(single.Select(result => (result.ProductId, result.Score)),
            repeated.Select(result => (result.ProductId, result.Score)));
        Assert.Equal(["samsung"], repeated[0].MatchedTerms[Zone.Title]);
    }

    private sealed class FakeProductRepository(IReadOnlyList<Product> products) : IProductRepository
    {
        public IReadOnlyList<Product> GetAll() => products;
        public Product? GetById(int id) => products.FirstOrDefault(product => product.Id == id);
    }
}
