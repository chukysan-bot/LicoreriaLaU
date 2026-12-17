using System.ComponentModel.DataAnnotations;

namespace LicoreriaLaU.ViewModels;

public class ProductoCreateViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
    [Display(Name = "Nombre del producto")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(0.01, 9999.99, ErrorMessage = "El precio debe ser un valor positivo.")]
    [Display(Name = "Precio (Bs.)")]
    public decimal Precio { get; set; }

    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, 100000, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock inicial")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Ingresa un ID de categoría válido.")]
    [Display(Name = "ID de Categoría")]
    public int CategoriaId { get; set; } = 2;
}
