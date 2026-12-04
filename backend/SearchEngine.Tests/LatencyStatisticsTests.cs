using SearchEngine.Business.Analytics;
using SearchEngine.Core.Common;
using Xunit;

namespace SearchEngine.Tests;

public class LatencyStatisticsTests
{
    [Fact]
    public void FromSamples_EvenCount_ComputesStatisticsWithoutChangingInput()
    {
        double[] samples = [4, 1, 3, 2];
        var stats = LatencyStatistics.FromSamples(samples, "test", ZoneMatchMode.Boolean);
        Assert.Equal(2.5, stats.MeanMs);
        Assert.Equal(2.5, stats.MedianMs);
        Assert.Equal(4, stats.P95Ms);
        Assert.Equal(4, stats.MaxMs);
        Assert.Equal(4, stats.Runs);
        Assert.Equal("test", stats.CombinationName);
        Assert.Equal(ZoneMatchMode.Boolean, stats.Mode);
        Assert.Equal(new double[] { 4, 1, 3, 2 }, samples);
    }

    [Fact]
    public void FromSamples_SingleSample_AllStatisticsEqualSample()
    {
        var stats = LatencyStatistics.FromSamples([5], "test", ZoneMatchMode.Proportional);
        Assert.Equal(5, stats.MeanMs);
        Assert.Equal(5, stats.MedianMs);
        Assert.Equal(5, stats.P95Ms);
        Assert.Equal(5, stats.MaxMs);
    }

    [Fact]
    public void FromSamples_TwentySamples_UsesNearestRank()
    {
        var stats = LatencyStatistics.FromSamples(Enumerable.Range(1, 20).Select(i => (double)i).ToArray(),
            "test", ZoneMatchMode.Proportional);
        Assert.Equal(19, stats.P95Ms);
    }

    [Fact]
    public void FromSamples_Empty_Throws()
    {
        Assert.Throws<ArgumentException>(() => LatencyStatistics.FromSamples([], "test", ZoneMatchMode.Boolean));
    }
}
