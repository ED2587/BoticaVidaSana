using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class Proveedor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Completa este campo."), RegularExpression(@"^[0-9]{11}$", ErrorMessage = "El RUC debe tener 11 dígitos.")]
        public string Ruc { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(120, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string RazonSocial { get; set; } = string.Empty;

        [RegularExpression(Reglas.Correo, ErrorMessage=Reglas.ErrorCorreo), StringLength(120, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [Display(Name="Correo electrónico")]
        public string? Correo { get; set; }

        [StringLength(20, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [RegularExpression(@"^[0-9]{9}$", ErrorMessage="El teléfono debe tener exactamente 9 dígitos.")]
        [Display(Name="Teléfono")]
        public string? Telefono { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
