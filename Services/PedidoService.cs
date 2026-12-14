using LicoreriaLaU.DTOs;
using LicoreriaLaU.Interfaces;

namespace LicoreriaLaU.Services;

public class PedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> CrearPedidoAsync(CrearPedidoDto dto)
    {
        return _pedidoRepository.ProcesarPedidoAsync(dto);
    }

    public Task<ResumenEcommerceDto> ObtenerResumenAsync()
    {
        return _pedidoRepository.ObtenerResumenAnaliticoAsync();
    }
}