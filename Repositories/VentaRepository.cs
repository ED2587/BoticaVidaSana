using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace BoticaVidaSana_CSharp.Repositories;

public class VentaRepository
{
    static void Cobro(Venta v, decimal? recibido, string? operacion)
    {
        if(v.Pago=="Efectivo")
        {
            if(recibido is not decimal monto || monto<v.Total || monto>99999999999999999.99m || decimal.Round(monto,2)!=monto)
                throw new ValidationException("El efectivo debe cubrir el total y tener como máximo dos decimales.");
            v.Recibido=monto;
        }

    }

    public async Task Reponer(int id,int cantidad,string usuario)
    {
        if(!Reglas.IngresoValido(cantidad))throw new ValidationException(Reglas.ErrorIngreso);
        await using var tx=await db.Database.BeginTransactionAsync();
        await RegistrarMovimiento(id,cantidad,usuario,null);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    async Task RegistrarMovimiento(int id,int cambio,string usuario,Guid? clave)
    {
        await Mover(id,cambio);
        var p=await db.Productos.AsNoTracking().SingleAsync(x=>x.Id==id);
        db.Kardex.Add(new MovimientoStock{
            ProductoId=id,Producto=p.Nombre,Usuario=usuario,Cambio=cambio,Saldo=p.Stock,
            Tipo=clave==null?"Reposición":cambio<0?"Venta":"Anulación",ClaveVenta=clave
        });
    }

    readonly AppDbContext db;
    public VentaRepository(AppDbContext db) => this.db = db;

    // Reserva lógica: los pedidos abiertos comprometen stock sin descontarlo todavía.
    async Task<Producto> VerificarDisponible(int id, int cantidad, int? pedidoActual = null)
    {
        var p = await db.Productos.FromSqlInterpolated($"SELECT * FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK) WHERE Id={id}")
            .AsNoTracking().SingleOrDefaultAsync();
        if (p == null || !p.Activo || p.FechaVencimiento < Reloj.Ahora.Date)
            throw new ValidationException("Producto no disponible o vencido.");
        var reservado = await (from d in db.Detalles
            join v in db.Ventas on d.VentaId equals v.Id
            where d.ProductoId == id && v.Sesion != null && (pedidoActual == null || v.Id != pedidoActual)
                && (v.Estado == "Pendiente" || v.Estado == "Preparando" || v.Estado == "Listo")
            select (long?)d.Cantidad).SumAsync() ?? 0L;
        var disponible = Math.Max(0L, p.Stock - reservado);
        if (cantidad > disponible)
            throw new ValidationException($"Stock insuficiente de {p.Nombre}. Disponibles: {disponible} unidades.");
        return p;
    }

    public async Task<Venta> Registrar(Compra c, string usuario, string? sesion = null)
    {
        if (c.Clave == Guid.Empty || c.Items is not { Count: > 0 and <= 100 } ||
           c.Items.Any(i => i is null || i.Cantidad < 1 || i.Cantidad > 10000) ||
           c.Items.Select(i => i.Id).Distinct().Count() != c.Items.Count)
            throw new ValidationException("Revisa los artículos y cantidades del carrito.");
        await using var tx = await db.Database.BeginTransactionAsync();
        var v = new Venta { Clave = c.Clave, Usuario = usuario, Sesion = sesion };
        if (sesion != null)
        {
            if (string.IsNullOrWhiteSpace(c.Nombre) || c.Nombre.Length > 80 || !System.Text.RegularExpressions.Regex.IsMatch(c.Nombre.Trim(),Reglas.Nombre))
                throw new ValidationException("Indica tu nombre para el recojo.");
            v.Cliente = c.Nombre.Trim();
            v.Pago = "Al recoger";
            v.Estado = "Pendiente";
        }
        else
        {
            v.Pago = Metodo(c.Pago);
            if (c.ClienteId != null)
            {
                var cliente = await db.Clientes.SingleOrDefaultAsync(x => x.Id == c.ClienteId && x.Estado)
                    ?? throw new ValidationException("Cliente no disponible.");
                v.ClienteId = cliente.Id;
                v.Cliente = cliente.Nombres + " " + cliente.Apellidos;
            }
        }
        foreach (var i in c.Items.OrderBy(i => i.Id))
        {
            var p = await VerificarDisponible(i.Id, i.Cantidad);
            if (p.Precio != i.Precio)
                throw new ValidationException("Cambió el precio. Actualiza el catálogo.");
            if (sesion == null) await RegistrarMovimiento(i.Id, -i.Cantidad, usuario, v.Clave);
            v.Lineas.Add(new DetalleVenta { ProductoId = p.Id, Nombre = p.Nombre, Precio = p.Precio, Cantidad = i.Cantidad });
            v.Total += i.Cantidad * p.Precio;
        }
        v.Total += decimal.Round(v.Total * 0.18m, 2, MidpointRounding.AwayFromZero);
        if(sesion==null) Cobro(v,c.Recibido,c.Operacion);
        db.Ventas.Add(v);
        await db.SaveChangesAsync();
        if(sesion != null) { db.EventosPedido.Add(new EventoPedido { VentaId=v.Id, Estado=v.Estado, Usuario=usuario }); await db.SaveChangesAsync(); }
        await tx.CommitAsync();
        return v;
    }

    // Movimiento y saldo quedan dentro de la transacción de la operación.
    public Task Mover(int id, int cambio) =>
        db.Database.ExecuteSqlInterpolatedAsync($"EXEC dbo.sp_mover_stock {id},{cambio},{Reloj.Ahora.Date}");

    static string Metodo(string? pago) => pago is "Efectivo" or "Tarjeta" or "Yape" or "Plin"
        ? pago : throw new ValidationException("Selecciona el pago.");

    public async Task Cambiar(int id, string accion, string usuario, string? pago, decimal? recibido,string? operacion,string? motivo, string? propietario = null)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var v = await db.Ventas.FromSqlInterpolated($"SELECT * FROM dbo.Ventas WITH (UPDLOCK) WHERE Id={id}")
            .Include(x => x.Lineas).SingleOrDefaultAsync() ?? throw new ValidationException("Operación inexistente.");
        if(propietario != null && (v.Sesion != propietario || v.Estado != "Pendiente" || accion != "Anular")) throw new ValidationException("Solo puedes cancelar tus pedidos pendientes.");
        if (accion == "Listo" && v.Sesion != null && (v.Estado == "Pendiente" || v.Estado == "Preparando"))
        {
            foreach (var i in v.Lineas.OrderBy(x => x.ProductoId)) await VerificarDisponible(i.ProductoId, i.Cantidad, v.Id);
            v.Estado = "Listo";
        }
        else if (accion == "Cobrar" && v.Estado == "Listo" && v.Sesion != null)
        {
            v.Pago = Metodo(pago);
            Cobro(v,recibido,operacion);
            foreach (var i in v.Lineas.OrderBy(x => x.ProductoId))
            {
                await VerificarDisponible(i.ProductoId, i.Cantidad, v.Id);
                await RegistrarMovimiento(i.ProductoId, -i.Cantidad, usuario, v.Clave);
            }
            v.Estado = "Vendida";
            v.Fecha = Reloj.Ahora;
            v.Usuario = usuario;
        }
        else if (accion == "Anular" && v.Estado is "Vendida" or "Pendiente" or "Preparando" or "Listo")
        {
            if(string.IsNullOrWhiteSpace(motivo)||motivo.Trim().Length<3||motivo.Length>250)throw new ValidationException("Escribe el motivo de anulación (3 a 250 caracteres).");
            v.Motivo=motivo.Trim();
            if (v.Estado == "Vendida")
                foreach (var i in v.Lineas.OrderBy(x => x.ProductoId)) await RegistrarMovimiento(i.ProductoId, i.Cantidad, usuario, v.Clave);
            v.Estado = "Anulada";
            v.AnuladaPor = usuario;
            v.AnuladaEl = Reloj.Ahora;
        }
        else throw new ValidationException("La operación ya cambió de estado.");
        if(v.Sesion != null) db.EventosPedido.Add(new EventoPedido { VentaId=v.Id, Estado=v.Estado, Usuario=usuario });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
