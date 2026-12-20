using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BoticaVidaSana_CSharp.Models;

public class Ficha
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductoId { get; set; }
    [MaxLength(240)] public string? Descripcion { get; set; }
    public byte[]? Imagen { get; set; }
    public string? Formato { get; set; }
    public Guid Revision { get; set; }
}
