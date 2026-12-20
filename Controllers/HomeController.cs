using System.Diagnostics;
using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        [HttpGet]
        public async Task<IActionResult> Indicadores()
        {
            var hoy=Reloj.Ahora.Date;
            var inicio=hoy.AddDays(-6);
            var mes=new DateTime(hoy.Year,hoy.Month,1);
            var ventas=_context.Ventas.Where(x=>x.Estado=="Vendida" && x.Fecha<hoy.AddDays(1));
            var semana=ventas.Where(x=>x.Fecha>=inicio);
            var importes=await semana.Select(x=>new{x.Fecha,x.Total,x.Pago}).ToListAsync();
            var dias=Enumerable.Range(0,7).Select(i=>inicio.AddDays(i)).Select(d=>new{dia=d.ToString("dd/MM"),total=importes.Where(x=>x.Fecha.Date==d).Sum(x=>x.Total)});
            var pagos=importes.GroupBy(x=>x.Pago).Select(g=>new{nombre=g.Key,total=g.Sum(x=>x.Total)});
            var top=await semana.SelectMany(x=>x.Lineas).GroupBy(x=>new{x.ProductoId,x.Nombre})
                .Select(g=>new{nombre=g.Key.Nombre,total=g.Sum(x=>x.Cantidad)}).OrderByDescending(x=>x.total).Take(5).ToListAsync();
            var mensual=await ventas.Where(x=>x.Fecha>=mes).SumAsync(x=>x.Total);
            return Json(new{dias,pagos,top,mensual});
        }

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = Reloj.Ahora.Date;
            var ventas = _context.Ventas.Where(x => x.Estado == "Vendida" && x.Fecha >= hoy && x.Fecha < hoy.AddDays(1));
            ViewBag.Ingreso = await ventas.SumAsync(x => x.Total);
            ViewBag.N = await ventas.CountAsync();
            ViewBag.Pendientes = await _context.Ventas.CountAsync(x => x.Estado == "Pendiente");
            ViewBag.Valor = await _context.Productos.Where(p => p.Activo).SumAsync(p => p.Precio * p.Stock);
            var modelo = new InicioViewModel
            {
                TotalProductos = await _context.Productos.CountAsync(x => x.Activo),
                ProductosPorAgotarse = await _context.Productos.CountAsync(x => x.Stock <= 10 && x.Activo),
                ClientesActivos = await _context.Clientes.CountAsync(x => x.Estado),
                ProductosPorVencer = await _context.Productos.CountAsync(x => x.FechaVencimiento >= hoy && x.FechaVencimiento <= hoy.AddDays(60) && x.Activo),
                ProductosRecientes = await _context.Productos.Include(x => x.Categoria)
                    .OrderBy(x => x.Nombre).Take(6).ToListAsync()
            };
            return View(modelo);
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
