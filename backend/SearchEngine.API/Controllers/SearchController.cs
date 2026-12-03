using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

public sealed record SearchResponse(
    string Query,
    IReadOnlyList<string> Terms,
    string Mode,
    ZoneWeights Weights,
    int CandidateCount,
    int TotalMatches,
    int Page,
    int PageSize,
    int TotalPages,
    double ElapsedMilliseconds,
    IReadOnlyList<SearchItemResponse> Items);

public sealed record SearchItemResponse(
    int Rank,
    int ProductId,
    string Title,
    string Brand,
    string Category,
    decimal Price,
    double Rating,
    int ReviewCount,
    double Score,
    RankingZoneScores ZoneScores,
    RankingMatchedTerms MatchedTerms);

[ApiController]
[Route("api/search")]
public sealed class SearchController(ISearchService searchService) : ControllerBase
{
    /// <summary>Sorguya uyan ürünleri filtreler ve skor sırasıyla sayfalar.</summary>
    [HttpGet]
    public ActionResult<SearchResponse> Search([FromQuery] SearchQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Query))
            return Problem("Arama terimi girin", statusCode: StatusCodes.Status400BadRequest);

        var request = query.ToSearchRequest(out var error);
        if (request is null)
            return Problem(error, statusCode: StatusCodes.Status400BadRequest);

        SearchResult result;
        try
        {
            result = searchService.Search(request);
        }
        catch (ArgumentException ex)
        {
            return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        return new SearchResponse(
            result.Query,
            result.Terms,
            result.Mode.ToString(),
            result.Weights,
            result.CandidateCount,
            result.TotalMatches,
            result.Page,
            result.PageSize,
            result.TotalPages,
            result.ElapsedMilliseconds,
            result.Items.Select(ToItem).ToArray());
    }

    private static SearchItemResponse ToItem(SearchHit hit)
    {
        var product = hit.Product;
        var scores = hit.ZoneScores;
        var terms = hit.MatchedTerms;

        return new SearchItemResponse(
            hit.Rank,
            product.Id,
            product.Title,
            product.Brand,
            product.Category,
            product.Price,
            product.Rating,
            product.Reviews.Count,
            hit.Score,
            new RankingZoneScores(
                scores.GetValueOrDefault(Zone.Title),
                scores.GetValueOrDefault(Zone.Brand),
                scores.GetValueOrDefault(Zone.Description),
                scores.GetValueOrDefault(Zone.Review)),
            new RankingMatchedTerms(
                terms.GetValueOrDefault(Zone.Title) ?? [],
                terms.GetValueOrDefault(Zone.Brand) ?? [],
                terms.GetValueOrDefault(Zone.Description) ?? [],
                terms.GetValueOrDefault(Zone.Review) ?? []));
    }
}
