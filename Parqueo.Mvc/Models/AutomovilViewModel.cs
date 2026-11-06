using System.ComponentModel.DataAnnotations;

namespace Parqueo.Mvc.Models;

public class AutomovilViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El color es obligatorio.")]
    [StringLength(50)]
    [Display(Name = "Color")]
    public string Color { get; set; } = string.Empty;

    [Required(ErrorMessage = "El año es obligatorio.")]
    [Range(1900, 2100, ErrorMessage = "Ingrese un año válido.")]
    [Display(Name = "Año")]
    public int Anio { get; set; }

    [Required(ErrorMessage = "El fabricante es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Fabricante")]
    public string Fabricante { get; set; } = string.Empty;

    [Required(ErrorMessage = "El tipo es obligatorio.")]
    [Display(Name = "Tipo de automóvil")]
    public string Tipo { get; set; } = string.Empty;
}
