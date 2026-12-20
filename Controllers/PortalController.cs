using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Controllers;

public static class Visitante
{
    public static string PedidoId(HttpContext ctx) => ctx.User.IsInRole("CLIENTE") ? "cliente:" + ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value : Id(ctx);
    public static string Id(HttpContext ctx)
    {
        var id = ctx.Session.GetString("sala");
        if (id == null) { id = Guid.NewGuid().ToString("N"); ctx.Session.SetString("sala", id); }
        return id;
    }
}
public partial class PortalController : Controller
{
    readonly AppDbContext db;
    public PortalController(AppDbContext db) => this.db = db;

    public async Task<IActionResult> Index()
    {
        Visitante.Id(HttpContext);
        var sala = Visitante.PedidoId(HttpContext);
        ViewBag.Pedidos = await db.Ventas.Where(v => v.Sesion == sala).OrderByDescending(v => v.Id).Take(5).ToListAsync();
        ViewBag.Categorias = await db.Categorias.OrderBy(x => x.Nombre).ToListAsync();
        return View();
    }
    [HttpGet]
    public async Task<IActionResult> MisPedidos()
    {
        var sala=Visitante.PedidoId(HttpContext);
        return View(await db.Ventas.AsNoTracking().Where(v=>v.Sesion==sala).OrderByDescending(v=>v.Id).ToListAsync());
    }
    [HttpGet]
    public async Task<IActionResult> PedidoDetalle(string? id)
    {
        var pedido = await BuscarPedido(id).Include(x => x.Lineas).SingleOrDefaultAsync();
        if (pedido == null) return NotFound();
        if (!Guid.TryParse(id, out _))
            return RedirectToAction(nameof(PedidoDetalle), new { id = pedido.Clave });

        ViewBag.Eventos = await db.EventosPedido.AsNoTracking()
            .Where(e => e.VentaId == pedido.Id).OrderBy(e => e.Id).ToListAsync();
        return View(pedido);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancelar(string? id, [FromServices] VentaRepository repo)
    {
        var pedido = await BuscarPedido(id).Select(x => new { x.Id, x.Clave, x.Sesion }).SingleOrDefaultAsync();
        if (pedido == null) return NotFound();

        try { await repo.Cambiar(pedido.Id,"Anular","Cliente",null,null,null,"Cancelado por el cliente",pedido.Sesion); }
        catch(System.ComponentModel.DataAnnotations.ValidationException e) { TempData["Error"]=e.Message; }
        return RedirectToAction(nameof(PedidoDetalle), new { id = pedido.Clave });
    }

    private IQueryable<Venta> BuscarPedido(string? id)
    {
        var propietario = Visitante.PedidoId(HttpContext);
        var pedidos = db.Ventas.AsNoTracking().Where(x => x.Sesion == propietario);
        if (Guid.TryParse(id, out var referencia))
            return pedidos.Where(x => x.Clave == referencia);

        return int.TryParse(id, out var numero)
            ? pedidos.Where(x => x.Id == numero)
            : pedidos.Where(x => false);
    }

}
[ApiController, Route("api/productos")]
public partial class ProductosApiController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromServices] AppDbContext db, string? texto, int? categoria, int pagina = 1)
    {
        var hoy = Reloj.Ahora.Date;
        var reservas = from d in db.Detalles join v in db.Ventas on d.VentaId equals v.Id
            where v.Sesion != null && (v.Estado == "Pendiente" || v.Estado == "Preparando" || v.Estado == "Listo")
            select d;
        var q = db.Productos.Where(x => x.Activo && x.FechaVencimiento >= hoy)
            .Select(x => new { Producto = x, Stock = x.Stock - (reservas.Where(d => d.ProductoId == x.Id).Sum(d => (long?)d.Cantidad) ?? 0L) })
            .Where(x => x.Stock > 0);
        if (texto != null) q = q.Where(x => x.Producto.Nombre.Contains(texto) || x.Producto.Codigo.Contains(texto));
        if (categoria != null) q = q.Where(x => x.Producto.CategoriaProductoId == categoria);
        var paginas = Math.Max(1, (await q.CountAsync() + 11) / 12);
        pagina = Math.Clamp(pagina, 1, paginas);
        var datos = await q.OrderBy(x => x.Producto.Nombre).ThenBy(x => x.Producto.Id).Skip((pagina - 1) * 12).Take(12)
          .Select(x => new { x.Producto.Id, x.Producto.Nombre, x.Producto.Codigo, x.Producto.Precio, x.Stock, Categoria = x.Producto.Categoria!.Nombre }).ToListAsync();
        return Ok(new { datos, pagina, paginas });
    }
}
