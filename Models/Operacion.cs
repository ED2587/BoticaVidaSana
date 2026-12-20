using System.ComponentModel.DataAnnotations.Schema;
namespace BoticaVidaSana_CSharp.Models;

public class Venta
{
    public int Id { get; set; }
    public Guid Clave { get; set; }
    public DateTime Fecha { get; set; } = Reloj.Ahora;
    public string Cliente { get; set; } = "Consumidor final";
    public int? ClienteId { get; set; }
    public string Usuario { get; set; } = "";
    public string Pago { get; set; } = "";
    public string Estado { get; set; } = "Vendida";
    public string? Motivo { get; set; }
    public string? Operacion { get; set; }
    [Column(TypeName="decimal(19,2)")] public decimal? Recibido { get; set; }
    public string? AnuladaPor { get; set; }
    public DateTime? AnuladaEl { get; set; }
    public string? Sesion { get; set; }
    [Column(TypeName = "decimal(19,2)")] public decimal Total { get; set; }
    public List<DetalleVenta> Lineas { get; set; } = new();
}
public class DetalleVenta
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public int ProductoId { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    [Column(TypeName = "decimal(10,2)")] public decimal Precio { get; set; }
}
public class Mensaje
{
    public int Id { get; set; }
    public string? Tipo { get; set; }
    public int? ProductoId { get; set; }
    public string Sala { get; set; } = "";
    public string Autor { get; set; } = "";
    [Column(TypeName = "nvarchar(30)")] public string? RolAutor { get; set; }
    public string Texto { get; set; } = "";
    public DateTime Fecha { get; set; } = Reloj.Ahora;
}
public static class Reloj
{
    public static DateTime Ahora => DateTime.SpecifyKind(DateTime.UtcNow.AddHours(-5), DateTimeKind.Unspecified);
}
public record Item(int Id, int Cantidad, decimal Precio);
public record Compra(Guid Clave, int? ClienteId, string? Nombre, string? Pago, List<Item> Items,decimal? Recibido=null,string? Operacion=null);

public class MovimientoStock
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = Reloj.Ahora;
    public int ProductoId { get; set; }
    public string Producto { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Cambio { get; set; }
    public int Saldo { get; set; }
    public Guid? ClaveVenta { get; set; }
}

public class EventoPedido
{
 public int Id {get;set;}
 public int VentaId {get;set;}
 public string Estado {get;set;} = "";
 public string Usuario {get;set;} = "";
 public DateTime Fecha {get;set;} = Reloj.Ahora;
}
