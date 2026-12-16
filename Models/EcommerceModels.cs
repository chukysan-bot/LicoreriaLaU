using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LicoreriaLaU.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre de la categoría es obligatorio."), StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
}

public class Producto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio."), StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
    [Precision(18, 2)]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona o ingresa una categoría válida.")]
    public int CategoriaId { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public virtual ICollection<DetallePedido> DetallesPedido { get; set; } = new HashSet<DetallePedido>();
}

public class Pedido
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; } = DateTime.UtcNow;

    [Required, StringLength(100)]
    public string ClienteNombre { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string ClienteEmail { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Total { get; set; }

    public virtual ICollection<DetallePedido> Detalles { get; set; } = new HashSet<DetallePedido>();
}

public class DetallePedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }
    public virtual Pedido Pedido { get; set; } = null!;

    public int ProductoId { get; set; }
    public virtual Producto Producto { get; set; } = null!;

    public int Cantidad { get; set; }

    [Precision(18, 2)]
    public decimal PrecioUnitario { get; set; }

    [Precision(18, 2)]
    public decimal Subtotal { get; set; }
}