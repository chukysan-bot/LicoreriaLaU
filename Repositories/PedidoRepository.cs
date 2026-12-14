using LicoreriaLaU.Data;
using LicoreriaLaU.DTOs;
using LicoreriaLaU.Interfaces;
using LicoreriaLaU.Models;
using Microsoft.EntityFrameworkCore;

namespace LicoreriaLaU.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly ApplicationDbContext _context;

    public PedidoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(bool Exito, string Error, int CodigoHttp, PedidoConfirmadoDto? Resultado)> ProcesarPedidoAsync(CrearPedidoDto dto)
    {
        await using var tx = await _context.Database.BeginTransactionAsync();

        try
        {
            var pedido = new Pedido
            {
                Fecha = DateTime.UtcNow,
                ClienteNombre = dto.ClienteNombre.Trim(),
                ClienteEmail = dto.ClienteEmail.Trim(),
                Total = 0m
            };

            decimal totalPedido = 0m;
            int totalArticulos = 0;

            foreach (var item in dto.Items)
            {
                var producto = await _context.Productos
                    .FirstOrDefaultAsync(p => p.Id == item.ProductoId);

                if (producto is null)
                {
                    await tx.RollbackAsync();
                    return (false, $"El producto con ID {item.ProductoId} no existe.", 404, null);
                }

                if (producto.Stock < item.Cantidad)
                {
                    await tx.RollbackAsync();
                    return (false, $"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}, solicitado: {item.Cantidad}.", 409, null);
                }

                decimal precioUnitario = producto.Precio;
                decimal subtotal = precioUnitario * item.Cantidad;

                producto.Stock -= item.Cantidad;
                totalPedido += subtotal;
                totalArticulos += item.Cantidad;

                pedido.Detalles.Add(new DetallePedido
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = subtotal
                });
            }

            pedido.Total = totalPedido;

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            var confirmado = new PedidoConfirmadoDto(
                pedido.Id,
                pedido.Fecha,
                pedido.ClienteNombre,
                pedido.Total,
                totalArticulos
            );

            return (true, string.Empty, 201, confirmado);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Error al procesar el pedido: {ex.Message}", 500, null);
        }
    }

    public async Task<ResumenEcommerceDto> ObtenerResumenAnaliticoAsync()
    {
        var ingresosTotales = await _context.Pedidos
            .AsNoTracking()
            .Select(p => (decimal?)p.Total)
            .SumAsync() ?? 0m;

        var totalPedidos = await _context.Pedidos
            .AsNoTracking()
            .CountAsync();

        var topProductos = await _context.DetallesPedido
            .AsNoTracking()
            .GroupBy(d => new { d.ProductoId, d.Producto.Nombre })
            .OrderByDescending(g => g.Sum(x => x.Cantidad))
            .Take(3)
            .Select(g => new TopProductoDto(
                g.Key.ProductoId,
                g.Key.Nombre,
                g.Sum(x => x.Cantidad),
                g.Sum(x => x.Subtotal)
            ))
            .ToListAsync();

        var alertasStock = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Stock <= 5)
            .OrderBy(p => p.Stock)
            .Select(p => new StockCriticoDto(
                p.Id,
                p.Nombre,
                p.Stock
            ))
            .ToListAsync();

        return new ResumenEcommerceDto(
            ingresosTotales,
            totalPedidos,
            topProductos,
            alertasStock
        );
    }
}