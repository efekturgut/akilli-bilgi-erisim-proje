using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

public sealed record RankingScoreRequest(
    string? Query,
    ZoneWeights? Weights = null,
    string? Mode = null,
    int Top = 20);

public sealed record RankingScoreResponse(
    string Query,
    IReadOnlyList<string> Terms,
    ZoneWeights Weights,
    string Mode,
    int TotalMatches,
    IReadOnlyList<RankingScoreResult> Results);

public sealed record RankingScoreResult(
    int Rank,
    int ProductId,
    string Title,
    string Brand,
    string Category,
    double Rating,
    double Score,
    RankingZoneScores ZoneScores,
    RankingMatchedTerms MatchedTerms);

public sealed record RankingZoneScores(double Title, double Brand, double Description, double Review);

public sealed record RankingMatchedTerms(
    IReadOnlyList<string> Title,
    IReadOnlyList<string> Brand,
    IReadOnlyList<string> Description,
    IReadOnlyList<string> Review);

[ApiController]
[Route("api/ranking")]
public sealed class RankingController(
    IWeightedZoneScorer scorer,
    ITextPreprocessor preprocessor,
    IProductService productService) : ControllerBase
{
    /// <summary>Varsayılan bölge ağırlıklarını döndürür.</summary>
    [HttpGet("weights/default")]
    public ActionResult<ZoneWeights> GetDefaultWeights() => ZoneWeights.Default;

    /// <summary>Sorguyu ön işler ve seçilen ağırlıklarla sıralanan ürünleri döndürür.</summary>
    [HttpPost("score")]
    public ActionResult<RankingScoreResponse> Score([FromBody] RankingScoreRequest request)
    {
        var query = request.Query ?? string.Empty;
        var terms = preprocessor.GetTerms(query);
        if (terms.Count == 0)
            return Problem("Geçerli bir arama terimi girin", statusCode: StatusCodes.Status400BadRequest);

        var weights = request.Weights ?? ZoneWeights.Default;
        if (!weights.TryValidate(out var error))
            return Problem(error, statusCode: StatusCodes.Status400BadRequest);

        // Yalnızca mod adlarını kabul et; Enum.TryParse "1" ve tanımsız "2" gibi sayıları da kabul eder.
        var mode = ZoneMatchMode.Proportional;
        if (request.Mode is not null
            && (!Enum.TryParse(request.Mode, ignoreCase: true, out mode)
                || !Enum.IsDefined(mode)
                || !string.Equals(request.Mode, mode.ToString(), StringComparison.OrdinalIgnoreCase)))
        {
            return Problem("Eşleşme modu Proportional veya Boolean olmalıdır.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var scoredProducts = scorer.Score(terms, weights, mode);
        var results = scoredProducts.Take(Math.Clamp(request.Top, 1, 100)).Select(ToResult).ToArray();

        return new RankingScoreResponse(query, terms, weights, mode.ToString(), scoredProducts.Count, results);
    }

    private RankingScoreResult ToResult(ScoredProduct scored, int index)
    {
        var product = productService.GetById(scored.ProductId)
            ?? throw new InvalidOperationException($"Skorlanan {scored.ProductId} numaralı ürün katalogda bulunamadı.");
        var scores = scored.ZoneScores;
        var terms = scored.MatchedTerms;

        return new RankingScoreResult(
            index + 1,
            product.Id,
            product.Title,
            product.Brand,
            product.Category,
            product.Rating,
            scored.Score,
            new RankingZoneScores(scores[Zone.Title], scores[Zone.Brand], scores[Zone.Description], scores[Zone.Review]),
            new RankingMatchedTerms(terms[Zone.Title], terms[Zone.Brand], terms[Zone.Description], terms[Zone.Review]));
    }
}
