using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Completa este campo."), StringLength(50, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        [Display(Name = "Usuario")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
