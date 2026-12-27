using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

public sealed record IndexPostingResponse(int ProductId, int TermFrequency, string? ProductTitle);

public sealed record IndexPostingsResponse(
    Zone Zone,
    string InputTerm,
    string ProcessedTerm,
    int DocumentFrequency,
    IReadOnlyList<IndexPostingResponse> Postings);

[ApiController]
[Route("api/index")]
public sealed class IndexController(
    IZoneIndexService indexService,
    ITextPreprocessor preprocessor,
    IProductService productService) : ControllerBase
{
    /// <summary>Dört bölgenin indeks istatistiklerini döndürür.</summary>
    [HttpGet("stats")]
    public ActionResult<IReadOnlyList<ZoneIndexStatistics>> GetStatistics([FromQuery] int top = 10)
    {
        var topTermCount = Math.Clamp(top, 1, 50);
        var statistics = Enum.GetValues<Zone>()
            .Select(zone => indexService.GetStatistics(zone, topTermCount))
            .ToArray();

        return Ok(statistics);
    }

    /// <summary>Bölgenin terimlerini isteğe bağlı ön işlenmiş önekle filtreler.</summary>
    [HttpGet("{zone}/terms")]
    public ActionResult<IReadOnlyList<string>> GetTerms(
        [FromRoute] string zone,
        [FromQuery] string? prefix = null,
        [FromQuery] int take = 50)
    {
        if (!TryParseZone(zone, out var parsedZone))
            return InvalidZone();

        var processedPrefix = preprocessor.GetTerms(prefix).FirstOrDefault();
        if (processedPrefix is null && !string.IsNullOrWhiteSpace(prefix))
            return Ok(Array.Empty<string>());

        return Ok(indexService.GetTerms(parsedZone, processedPrefix, take));
    }

    /// <summary>Ön işlenmiş tek terimin belge frekansını ve ürün kayıtlarını döndürür.</summary>
    [HttpGet("{zone}/postings/{term}")]
    public ActionResult<IndexPostingsResponse> GetPostings(
        [FromRoute] string zone,
        [FromRoute] string term,
        [FromQuery] int take = 100)
    {
        if (!TryParseZone(zone, out var parsedZone))
            return InvalidZone();

        var terms = preprocessor.GetTerms(term);
        if (terms.Count == 0)
            return Problem("geçerli bir terim girin", statusCode: StatusCodes.Status400BadRequest);
        if (terms.Count > 1)
            return Problem("tek bir terim girin", statusCode: StatusCodes.Status400BadRequest);

        var processedTerm = terms[0];
        var documentFrequency = indexService.GetDocumentFrequency(parsedZone, processedTerm);
        var postings = indexService.GetPostings(parsedZone, processedTerm)
            .Take(Math.Clamp(take, 1, 500))
            .Select(posting => new IndexPostingResponse(
                posting.ProductId,
                posting.TermFrequency,
                productService.GetById(posting.ProductId)?.Title))
            .ToArray();

        return new IndexPostingsResponse(parsedZone, term, processedTerm, documentFrequency, postings);
    }

    // Enum.TryParse sayısal değerleri de kabul eder; URL'de yalnızca bölge adları geçerlidir.
    private static bool TryParseZone(string value, out Zone zone) =>
        Enum.TryParse(value, ignoreCase: true, out zone)
        && Enum.IsDefined(zone)
        && string.Equals(value, zone.ToString(), StringComparison.OrdinalIgnoreCase);

    private ObjectResult InvalidZone() =>
        Problem("Geçersiz bölge. Title, Brand, Description veya Review girin.",
            statusCode: StatusCodes.Status400BadRequest);
}
