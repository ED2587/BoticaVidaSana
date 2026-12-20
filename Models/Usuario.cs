using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Completa este campo."), StringLength(50, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(400, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string PasswordHash { get; set; } = string.Empty;

        [Required(ErrorMessage = "Completa este campo."), StringLength(30, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string Rol { get; set; } = "CAJERO";

        public bool Estado { get; set; } = true;
    }
}
