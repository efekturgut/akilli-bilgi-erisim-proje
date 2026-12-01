using SearchEngine.Core.Common;
using Xunit;

namespace SearchEngine.Tests;

public class ZoneWeightsTests
{
    [Fact]
    public void Default_IsValidAndSumsToOne()
    {
        var weights = ZoneWeights.Default;

        Assert.True(weights.TryValidate(out var error));
        Assert.Null(error);
        Assert.Equal(1.0, Enum.GetValues<Zone>().Sum(weights.Get), precision: 6);
    }

    [Theory]
    [InlineData(0.5, 0.5, 0.5, 0.0)]
    [InlineData(-0.1, 0.5, 0.3, 0.3)]
    public void TryValidate_RejectsInvalidWeightsWithAnError(double title, double brand, double description, double review)
    {
        var weights = new ZoneWeights(title, brand, description, review);

        Assert.False(weights.TryValidate(out var error));
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void TryValidate_AcceptsTotalWithinTolerance()
    {
        var weights = new ZoneWeights(0.4, 0.3, 0.2, 0.1004);

        Assert.True(weights.TryValidate(out var error));
        Assert.Null(error);
    }
}
