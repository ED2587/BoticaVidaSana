using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Microsoft.Data.SqlClient;
namespace BoticaVidaSana_CSharp.Controllers;

[Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
public class MovimientosController : Controller
{
    readonly AppDbContext db;
    readonly VentaRepository repo;
    public MovimientosController(AppDbContext db, VentaRepository repo) { this.db = db; this.repo = repo; }

    [HttpPost("/api/ventas"), ValidateAntiForgeryToken]
    public Task<IActionResult> Registrar([FromBody] Compra c) => Guardar(c, false);

    [AllowAnonymous, HttpPost("/api/pedidos"), ValidateAntiForgeryToken]
    public Task<IActionResult> Pedido([FromBody] Compra c) => Guardar(c, true);

    async Task<IActionResult> Guardar(Compra c, bool pedido)
    {
        if (!ModelState.IsValid || c == null) return BadRequest("Carrito inválido.");
        try
        {
            var v = await repo.Registrar(c, pedido ? "Portal" : User.Identity!.Name!, pedido ? Visitante.PedidoId(HttpContext) : null);
            return Ok(new { v.Id, Referencia = v.Clave, v.Estado, v.Total });
        }
        catch (ValidationException e) { return BadRequest(e.Message); }
        catch (SqlException e) when (e.Number == 50001) { return Conflict(e.Message); }
        catch (DbUpdateException) { return Conflict("Comprueba el historial antes de repetir esta operación."); }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cambiar(int id, string accion, string? pago,decimal? recibido,string? operacion,string? motivo, bool volverPedidos = false)
    {
        if (accion == "Cobrar" && !User.IsInRole("CAJERO") && !User.IsInRole("ADMINISTRADOR")) return Forbid();
        if ((accion == "Preparar" || accion == "Listo") && !User.IsInRole("FARMACEUTICO") && !User.IsInRole("ADMINISTRADOR")) return Forbid();
        if (accion == "Anular" && !User.IsInRole("ADMINISTRADOR") && !User.IsInRole("FARMACEUTICO")) return Forbid();
        if(!ModelState.IsValid){TempData["Error"]="Comprueba los datos del cobro.";return RedirectToAction(nameof(Detalle),new{id});}
        try { await repo.Cambiar(id, accion, User.Identity!.Name!, pago,recibido,operacion,motivo);TempData["Mensaje"]=accion=="Anular"?"Operación anulada.":accion=="Cobrar"?"Cobro registrado.":"Estado del pedido actualizado."; }
        catch (ValidationException e) { TempData["Error"] = e.Message; }
        catch (SqlException e) when (e.Number == 50001) { TempData["Error"] = e.Message; }
        return volverPedidos ? RedirectToAction(nameof(Pedidos)) : RedirectToAction(nameof(Detalle), new { id });
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var v = await db.Ventas.Include(x => x.Lineas).SingleOrDefaultAsync(x => x.Id == id);
        return v == null ? NotFound() : View(v);
    }

    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
    public Task<IActionResult> Reporte(DateTime? desde, DateTime? hasta, string? estado, string? texto, int pagina = 1)
        => Listado(desde, hasta, estado, texto, pagina, true);
    public Task<IActionResult> Pedidos(DateTime? desde, DateTime? hasta, string? estado, string? texto, int pagina = 1) => Listado(desde,hasta,estado,texto,pagina,false,true);
    public Task<IActionResult> Index(DateTime? desde, DateTime? hasta, string? estado, string? texto, int pagina = 1)
        => Listado(desde, hasta, estado, texto, pagina, false);

    async Task<IActionResult> Listado(DateTime? desde, DateTime? hasta, string? estado, string? texto, int pagina, bool reporte, bool pedidos = false)
    {
        var q = db.Ventas.AsNoTracking();
        if(pedidos) q=q.Where(x=>x.Sesion!=null);
        ViewBag.SoloPedidos=pedidos;
        if (desde > hasta || hasta >= DateTime.MaxValue.Date || !ModelState.IsValid)
        { TempData["Error"] = "Verifica las fechas."; return RedirectToAction("Index"); }
        if (desde != null) q = q.Where(x => x.Fecha >= desde.Value.Date);
        if (hasta != null) q = q.Where(x => x.Fecha < hasta.Value.Date.AddDays(1));
        if (estado != null) q = q.Where(x => x.Estado == estado);
        if (texto != null) q = q.Where(x => x.Cliente.Contains(texto) || x.Usuario.Contains(texto) || x.Pago.Contains(texto));
        ViewBag.Reporte = reporte;
        if (reporte)
        {
            var ventas = q.Where(x => x.Estado == "Vendida");
            ViewBag.Total = await ventas.SumAsync(x => x.Total);
            ViewBag.Cantidad = await ventas.CountAsync();
            ViewBag.Anuladas = await q.CountAsync(x => x.Estado == "Anulada");
            var top = await ventas.SelectMany(x => x.Lineas).GroupBy(x => new { x.ProductoId, x.Nombre })
                .Select(g => new { g.Key.Nombre, N = g.Sum(x => x.Cantidad) }).OrderByDescending(x => x.N).Take(5).ToListAsync();
            ViewBag.Top = string.Join(" · ", top.Select(x => $"{x.Nombre} ({x.N})"));
            var porUsuario = await ventas.GroupBy(x => x.Usuario).Select(g => new { g.Key, T = g.Sum(x => x.Total) }).ToListAsync();
            ViewBag.Resumen = string.Join(" · ", porUsuario.Select(x => $"{x.Key} S/ {x.T:F2}"));
        }
        int pages = Math.Max(1, (await q.CountAsync() + 9) / 10);
        pagina = Math.Clamp(pagina, 1, pages);
        ViewBag.Pages = pages;
        ViewBag.Page = pagina;
        return View("Index", await q.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id).Skip((pagina - 1) * 10).Take(10).ToListAsync());
    }
}
