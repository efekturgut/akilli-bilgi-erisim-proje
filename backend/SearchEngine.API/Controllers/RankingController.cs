using Microsoft.AspNetCore.Mvc;
using SearchEngine.Core.Common;

namespace SearchEngine.API.Controllers;

[ApiController]
[Route("api/ranking")]
public sealed class RankingController : ControllerBase
{
    /// <summary>Varsayılan bölge ağırlıklarını döndürür.</summary>
    [HttpGet("weights/default")]
    public ActionResult<ZoneWeights> GetDefaultWeights() => ZoneWeights.Default;
}
