using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Completa este campo."), RegularExpression(Reglas.Dni, ErrorMessage = "El DNI debe tener exactamente 8 dígitos, sin letras ni espacios.")]
        [Display(Name="DNI")]
        public string Dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(60, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [RegularExpression(Reglas.Nombre, ErrorMessage=Reglas.ErrorNombre)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(60, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [RegularExpression(Reglas.Nombre, ErrorMessage=Reglas.ErrorNombre)]
        public string Apellidos { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [Display(Name="Dirección")]
        public string? Direccion { get; set; }

        [Required(ErrorMessage="Ingresa el celular."), RegularExpression(Reglas.Celular, ErrorMessage=Reglas.ErrorCelular)]
        [Display(Name="Celular")]
        public string? Telefono { get; set; }

        [RegularExpression(Reglas.Correo, ErrorMessage=Reglas.ErrorCorreo), StringLength(80, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [Display(Name="Correo electrónico")]
        public string? Correo { get; set; }

        [Display(Name = "Activo")]
        public bool Estado { get; set; } = true;
    }
}
