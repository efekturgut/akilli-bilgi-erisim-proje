using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.DTOs;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.API.Controllers;

[ApiController]
[Route("api/filters")]
public sealed class FiltersController : ControllerBase
{
    private readonly IProductFilterService _filterService;

    public FiltersController(IProductFilterService filterService)
    {
        _filterService = filterService;
    }

    /// <summary>Arayüz için kategori/marka seçeneklerini (ürün sayılarıyla) ve fiyat aralığını döndürür.</summary>
    [HttpGet("options")]
    public ActionResult<FilterOptions> GetOptions() => _filterService.GetOptions();
}
