using LicoreriaLaU.DTOs;

namespace LicoreriaLaU.Interfaces;

public interface IPedidoRepository
{
    Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> ProcesarPedidoAsync(CrearPedidoDto dto);
    Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync();
}