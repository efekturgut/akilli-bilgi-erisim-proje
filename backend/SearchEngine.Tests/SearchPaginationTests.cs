using SearchEngine.Business.Search;
using Xunit;

namespace SearchEngine.Tests;

public class SearchPaginationTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-3, 1)]
    [InlineData(4, 4)]
    public void NormalizePage_ReturnsPageAtLeastOne(int page, int expected) =>
        Assert.Equal(expected, SearchPagination.NormalizePage(page));

    [Theory]
    [InlineData(0, 20)]
    [InlineData(500, 100)]
    [InlineData(10, 10)]
    public void NormalizePageSize_ReturnsDefaultOrLimitsSize(int size, int expected) =>
        Assert.Equal(expected, SearchPagination.NormalizePageSize(size));

    [Theory]
    [InlineData(0, 20, 0)]
    [InlineData(21, 20, 2)]
    [InlineData(20, 20, 1)]
    public void TotalPages_RoundsUpForPartialPages(int total, int size, int expected) =>
        Assert.Equal(expected, SearchPagination.TotalPages(total, size));

    [Fact]
    public void Slice_OnLastPage_ReturnsRemainingItems()
    {
        var items = Enumerable.Range(1, 25).ToArray();

        Assert.Equal([21, 22, 23, 24, 25], SearchPagination.Slice(items, page: 3, size: 10));
    }

    [Fact]
    public void Slice_BeyondLastPage_ReturnsEmpty()
    {
        var items = Enumerable.Range(1, 25).ToArray();

        Assert.Empty(SearchPagination.Slice(items, page: 9, size: 10));
    }
}
