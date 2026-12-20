using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Controllers;

[Authorize(Roles="ADMINISTRADOR,FARMACEUTICO")]
public class InformesController:Controller
{
    readonly AppDbContext db;
    public InformesController(AppDbContext db)=>this.db=db;

    IQueryable<MovimientoStock> Historial(string? texto,DateTime? desde,DateTime? hasta)
    {
        var q=db.Kardex.AsNoTracking();
        if(desde!=null)q=q.Where(x=>x.Fecha>=desde.Value.Date);
        if(hasta!=null)q=q.Where(x=>x.Fecha<hasta.Value.Date.AddDays(1));
        if(texto!=null)q=q.Where(x=>x.Producto.Contains(texto)||x.Usuario.Contains(texto)||x.Tipo.Contains(texto));
        return q.OrderByDescending(x=>x.Id);
    }
    bool Invalido(DateTime? desde,DateTime? hasta)=>!ModelState.IsValid||desde>hasta||hasta>=DateTime.MaxValue.Date;
    public async Task<IActionResult> Kardex(string? texto,DateTime? desde,DateTime? hasta,int pagina=1)
    {
        if(Invalido(desde,hasta)){TempData["Error"]="Verifica las fechas.";return RedirectToAction(nameof(Kardex));}
        var q=Historial(texto,desde,hasta);
        int paginas=Math.Max(1,(await q.CountAsync()+14)/15);
        pagina=Math.Clamp(pagina,1,paginas);
        ViewBag.Actual=pagina;
        ViewBag.Paginas=paginas;
        return View(await q.Skip((pagina-1)*15).Take(15).ToListAsync());
    }

    public async Task<IActionResult> Datos(string tipo,string? texto,string? estado,string? filtro,DateTime? desde,DateTime? hasta)
    {
        if(Invalido(desde,hasta))return BadRequest("Verifica las fechas.");
        if(tipo=="Kardex")
        {
            var datos=await Historial(texto,desde,hasta).ToListAsync();
            return Json(new{columnas=new[]{"Fecha","Producto","Concepto","Usuario","Anterior","Cambio","Saldo"},filas=datos.Select(x=>new object[]{x.Fecha.ToString("dd/MM/yyyy HH:mm"),x.Producto,x.Tipo,x.Usuario,x.Saldo-x.Cambio,x.Cambio,x.Saldo})});
        }
        if(tipo=="Existencias")
        {
            var hoy=Reloj.Ahora.Date;
            var p=db.Productos.AsNoTracking().AsQueryable();
            if(texto!=null)p=p.Where(x=>x.Nombre.Contains(texto)||x.Categoria!.Nombre.Contains(texto)||x.Proveedor!.RazonSocial.Contains(texto));
            if(filtro=="Bajo")p=p.Where(x=>x.Stock<=10);
            if(filtro=="Vencidos")p=p.Where(x=>x.FechaVencimiento<hoy);
            if(filtro=="Próximos")p=p.Where(x=>x.FechaVencimiento>=hoy&&x.FechaVencimiento<=hoy.AddDays(60));
            var datos=await p.OrderBy(x=>x.FechaVencimiento).ThenBy(x=>x.Id).Select(x=>new{x.Codigo,x.Nombre,Cat=x.Categoria!.Nombre,Prov=x.Proveedor!.RazonSocial,x.Stock,x.FechaVencimiento}).ToListAsync();
            return Json(new{columnas=new[]{"Código","Producto","Categoría","Proveedor","Unidades","Vence"},filas=datos.Select(x=>new object[]{x.Codigo,x.Nombre,x.Cat,x.Prov,x.Stock,x.FechaVencimiento.ToString("dd/MM/yyyy")})});
        }
        if(tipo!="Ventas")return BadRequest();
        var q=db.Ventas.AsNoTracking();
        if(desde!=null)q=q.Where(x=>x.Fecha>=desde.Value.Date);
        if(hasta!=null)q=q.Where(x=>x.Fecha<hasta.Value.Date.AddDays(1));
        if(estado!=null)q=q.Where(x=>x.Estado==estado);
        if(texto!=null)q=q.Where(x=>x.Cliente.Contains(texto)||x.Usuario.Contains(texto)||x.Pago.Contains(texto));
        var ventas=await q.OrderByDescending(x=>x.Fecha).ThenByDescending(x=>x.Id).ToListAsync();
        return Json(new{columnas=new[]{"N.º","Fecha","Cliente","Usuario","Pago","Estado","Total S/","Motivo"},total=ventas.Where(x=>x.Estado=="Vendida").Sum(x=>x.Total),filas=ventas.Select(x=>new object[]{x.Id,x.Fecha.ToString("dd/MM/yyyy HH:mm"),x.Cliente,x.Usuario,x.Pago,x.Estado,x.Total,x.Motivo??""})});
    }
}
