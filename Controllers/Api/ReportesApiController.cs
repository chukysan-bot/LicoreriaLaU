using LicoreriaLaU.Services;
using Microsoft.AspNetCore.Mvc;

namespace LicoreriaLaU.Controllers.Api;

[ApiController]
[Route("api/reportes")]
public class ReportesApiController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public ReportesApiController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    // GET /api/reportes/resumen-ecommerce
    [HttpGet("resumen-ecommerce")]
    public async Task<IActionResult> ObtenerResumen()
    {
        var resumen = await _pedidoService.ObtenerResumenAsync();
        return Ok(resumen);
    }
}