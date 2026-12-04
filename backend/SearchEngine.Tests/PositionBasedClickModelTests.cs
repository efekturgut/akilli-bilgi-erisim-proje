using SearchEngine.Business.Analytics;
using SearchEngine.Core.Common;
using SearchEngine.Core.Interfaces;
using Xunit;

namespace SearchEngine.Tests;

/// <summary>Tahmini PBM olasılıklarını, bağımsız tıklama varsayımını ve derinlik sınırını doğrular.</summary>
public class PositionBasedClickModelTests
{
    private readonly PositionBasedClickModel _model = new(ClickModelParameters.Default);

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 0.5)]
    [InlineData(7, 0.3333)]
    [InlineData(2, 0.6309)]
    public void ExaminationProbability_UsesPositionDiscount(int rank, double expected)
    {
        Assert.Equal(expected, _model.ExaminationProbability(rank), precision: 4);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ExaminationProbability_RejectsInvalidRank(int rank)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _model.ExaminationProbability(rank));
    }

    [Theory]
    [InlineData(true, 0.7)]
    [InlineData(false, 0.1)]
    public void ClickProbability_UsesRelevanceAttractiveness(bool relevant, double expected)
    {
        Assert.Equal(expected, _model.ClickProbability(1, relevant), precision: 10);
    }

    [Fact]
    public void Estimate_EmptyList_ReturnsZeros()
    {
        Assert.Equal(new ClickEstimate(0, 0, 0), _model.Estimate([], new HashSet<int>()));
    }

    [Fact]
    public void Estimate_SingleRelevantResult_ReturnsAttractiveness()
    {
        var result = _model.Estimate([1], new HashSet<int> { 1 });
        Assert.Equal(0.7, result.EstimatedCtr, precision: 10);
        Assert.Equal(0.7, result.ExpectedClicks, precision: 10);
        Assert.Equal(0.7, result.FirstResultCtr, precision: 10);
    }

    [Fact]
    public void Estimate_TwoResults_CombinesIndependentClickProbabilities()
    {
        var result = _model.Estimate([5, 6], new HashSet<int> { 5 });
        Assert.Equal(0.76309, result.ExpectedClicks, precision: 5);
        Assert.Equal(0.71893, result.EstimatedCtr, precision: 5);
        Assert.Equal(0.7, result.FirstResultCtr, precision: 10);
    }

    [Fact]
    public void Estimate_RelevantResultAtFirstPosition_HasHigherCtrThanAtTenth()
    {
        var ids = Enumerable.Range(1, 10).ToArray();
        var first = _model.Estimate(ids, new HashSet<int> { 1 });
        var tenth = _model.Estimate(ids, new HashSet<int> { 10 });
        Assert.True(first.EstimatedCtr > tenth.EstimatedCtr);
    }

    [Fact]
    public void Estimate_IgnoresResultsBeyondDepth()
    {
        var model = new PositionBasedClickModel(new ClickModelParameters(Depth: 3));
        var relevant = new HashSet<int> { 4, 5 };
        var result = model.Estimate([1, 2, 3, 4, 5], relevant);
        Assert.Equal(model.Estimate([1, 2, 3], relevant), result);
        Assert.Equal(0.21309, result.ExpectedClicks, precision: 5);
        Assert.Equal(0.1, result.FirstResultCtr, precision: 10);
    }

    [Fact]
    public void Constructor_RejectsInvalidParametersWithValidationMessage()
    {
        var parameters = new ClickModelParameters(RelevantAttractiveness: 1.5);
        parameters.TryValidate(out var error);
        var exception = Assert.Throws<ArgumentException>(() => new PositionBasedClickModel(parameters));
        Assert.Contains(error!, exception.Message);
    }
}
