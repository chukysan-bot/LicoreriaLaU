using LicoreriaLaU.DTOs;
using LicoreriaLaU.Services;
using Microsoft.AspNetCore.Mvc;

namespace LicoreriaLaU.Controllers.Api;

[ApiController]
[Route("api/pedidos")]
public class PedidosApiController : ControllerBase
{
    private readonly PedidoService _pedidoService;

    public PedidosApiController(PedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    // POST /api/pedidos
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearPedidoDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (exito, error, codigoHttp, resultado) = await _pedidoService.CrearPedidoAsync(dto);

        if (!exito)
        {
            return StatusCode(codigoHttp, new { mensaje = error });
        }

        return CreatedAtAction(nameof(Crear), new { id = resultado!.PedidoId }, resultado);
    }
}