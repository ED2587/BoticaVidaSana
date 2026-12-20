using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class Producto
 
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Completa este campo."), StringLength(20, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9_\-]*$",ErrorMessage="Usa letras, números, guiones o guiones bajos.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(120, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [RegularExpression(@"^(?=.*[A-Za-zÁÉÍÓÚÜÑáéíóúüñ])[^<>]+$",ErrorMessage="El nombre debe incluir letras y no contener etiquetas.")]
        [Display(Name = "Nombre del producto")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage="Escribe el precio.")]
        [Range(0.01, 99999999.99, ErrorMessage="El precio debe estar entre S/ 0.01 y S/ 99 999 999.99.")]
        [Display(Name = "Precio (S/)")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage="Escribe la cantidad disponible.")]
        [Display(Name="Existencias"), Range(0, int.MaxValue, ErrorMessage="Indica una cantidad entera de cero o más unidades.")]
        [Microsoft.AspNetCore.Mvc.ModelBinding.BindRequired, System.Text.Json.Serialization.JsonRequired]
        public int Stock { get; set; }

        [Required(ErrorMessage="Selecciona una fecha.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de vencimiento")]
        public DateTime FechaVencimiento { get; set; }

        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Required(ErrorMessage="Selecciona una opción.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría.")]
        [Display(Name = "Categoría")]
        public int CategoriaProductoId { get; set; }
        public CategoriaProducto? Categoria { get; set; }

        [Required(ErrorMessage="Selecciona una opción.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un proveedor.")]
        [Display(Name = "Proveedor")]
        public int ProveedorId { get; set; }
        public Proveedor? Proveedor { get; set; }
    }
}
