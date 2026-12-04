using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

/// <summary>Analiz isteği gövdesi: { "text": "..." }.</summary>
public sealed record AnalyzeRequest(string? Text);

/// <summary>Bir ürünün her bölgesinin (zone) ayrı ayrı ön işlenmiş hali.</summary>
public sealed record ProductPreprocessingResult(
    int ProductId,
    PreprocessingResult Title,
    PreprocessingResult Brand,
    PreprocessingResult Description,
    PreprocessingResult Review);

[ApiController]
[Route("api/preprocessing")]
public sealed class PreprocessingController : ControllerBase
{
    /// <summary>Analiz edilebilecek en uzun metin (karakter).</summary>
    public const int MaxTextLength = 2000;

    private readonly ITextPreprocessor _preprocessor;
    private readonly IProductService _productService;

    public PreprocessingController(ITextPreprocessor preprocessor, IProductService productService)
    {
        _preprocessor = preprocessor;
        _productService = productService;
    }

    /// <summary>Serbest metni normalleştirir, token'lara ayırır ve stop-word'leri çıkarır.</summary>
    [HttpPost("analyze")]
    public ActionResult<PreprocessingResult> Analyze([FromBody] AnalyzeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            return Problem("text boş olamaz.", statusCode: StatusCodes.Status400BadRequest);
        if (request.Text.Length > MaxTextLength)
            return Problem($"text en fazla {MaxTextLength} karakter olabilir.", statusCode: StatusCodes.Status400BadRequest);

        return _preprocessor.Process(request.Text);
    }

    /// <summary>Ürünün Title, Brand, Description ve Review bölgelerini ayrı ayrı ön işler; ürün yoksa 404.</summary>
    [HttpGet("products/{id:int}")]
    public ActionResult<ProductPreprocessingResult> GetProduct(int id)
    {
        var product = _productService.GetById(id);
        if (product is null)
            return NotFound();

        // Review bölgesi: tüm yorumlar tek metin olarak birleştirilip işlenir.
        return new ProductPreprocessingResult(
            product.Id,
            _preprocessor.Process(product.Title),
            _preprocessor.Process(product.Brand),
            _preprocessor.Process(product.Description),
            _preprocessor.Process(string.Join(' ', product.Reviews)));
    }
}
