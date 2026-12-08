using System.ComponentModel.DataAnnotations;

namespace LicoreriaLaU.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required, StringLength(60)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Rol { get; set; } = "Vendedor";

    public bool Activo { get; set; } = true;

    public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    public virtual ICollection<AbonoCredito> AbonosRegistrados { get; set; } = new HashSet<AbonoCredito>();
}

public class Categoria
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Descripcion { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
}

public class Proveedor
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string RazonSocial { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(150)]
    public string? Direccion { get; set; }

    public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
}

public class Producto
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(40)]
    public string? Presentacion { get; set; }

    [Range(0, 999999.99)]
    public decimal PrecioVenta { get; set; }

    [Range(0, 999999.99)]
    public decimal PrecioCompra { get; set; }

    [Range(0, 100000)]
    public int StockActual { get; set; }

    [Range(0, 100000)]
    public int StockMinimo { get; set; } = 5;

    // Nullable: destilados puros sin fecha; cervezas, cremas y bebidas acompañantes sí llevan fecha
    public DateTime? FechaVencimiento { get; set; }

    public int CategoriaId { get; set; }
    public virtual Categoria Categoria { get; set; } = null!;

    public int ProveedorId { get; set; }
    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual ICollection<DetalleVenta> DetallesVenta { get; set; } = new HashSet<DetalleVenta>();
}

public class Cliente
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string NombreCompleto { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [Range(0, 999999.99)]
    public decimal LimiteCredito { get; set; }

    [Range(0, 999999.99)]
    public decimal SaldoPendiente { get; set; }

    public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    public virtual ICollection<AbonoCredito> Abonos { get; set; } = new HashSet<AbonoCredito>();
}

public class Venta
{
    public int Id { get; set; }

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    [Required, StringLength(20)]
    public string TipoPago { get; set; } = "Contado";

    [Range(0, 999999.99)]
    public decimal Total { get; set; }

    public int UsuarioId { get; set; }
    public virtual Usuario Usuario { get; set; } = null!;

    public int? ClienteId { get; set; }
    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<DetalleVenta> Detalles { get; set; } = new HashSet<DetalleVenta>();
}

public class DetalleVenta
{
    public int Id { get; set; }

    public int VentaId { get; set; }
    public virtual Venta Venta { get; set; } = null!;

    public int ProductoId { get; set; }
    public virtual Producto Producto { get; set; } = null!;

    [Range(1, 100000)]
    public int Cantidad { get; set; }

    [Range(0, 999999.99)]
    public decimal PrecioUnitario { get; set; }

    [Range(0, 999999.99)]
    public decimal Subtotal { get; set; }
}

public class AbonoCredito
{
    public int Id { get; set; }

    public DateTime FechaAbono { get; set; } = DateTime.UtcNow;

    [Range(0.01, 999999.99)]
    public decimal Monto { get; set; }

    [StringLength(200)]
    public string? Observacion { get; set; }

    public int ClienteId { get; set; }
    public virtual Cliente Cliente { get; set; } = null!;

    public int UsuarioId { get; set; }
    public virtual Usuario Usuario { get; set; } = null!;
}