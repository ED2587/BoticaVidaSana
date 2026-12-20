using System.ComponentModel.DataAnnotations;

namespace BoticaVidaSana_CSharp.Models
{
    public class CategoriaProducto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Completa este campo."), StringLength(80, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Escribe como máximo {1} caracteres.")]
        public string? Descripcion { get; set; }

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
