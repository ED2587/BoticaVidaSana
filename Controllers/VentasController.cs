using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
    public class VentasController : Controller
    {
        private readonly AppDbContext _context;
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Rapido([Bind("Dni,Nombres,Apellidos,Direccion,Telefono,Correo")] Cliente cliente)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState.Values.SelectMany(x=>x.Errors).First().ErrorMessage);
            if(await _context.Clientes.AnyAsync(x=>x.Dni==cliente.Dni)) return Conflict("Ya existe ese DNI. Busca al cliente antes de registrar.");
            cliente.Estado=true;
            _context.Clientes.Add(cliente);
            try { await _context.SaveChangesAsync(); }
            catch(DbUpdateException){return Conflict("No se pudo guardar. Comprueba el DNI.");}
            return Ok(new{cliente.Id,cliente.Dni,nombre=cliente.Nombres+" "+cliente.Apellidos});
        }

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos.AsNoTracking()
                .Include(x => x.Categoria)
                .Where(x => x.Activo && x.Stock > 0 && x.FechaVencimiento >= Reloj.Ahora.Date)
                .OrderBy(x => x.Nombre).ToListAsync();
            ViewBag.Clientes = await _context.Clientes.AsNoTracking().Where(x => x.Estado)
                .OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres).ToListAsync();
            return View(productos);
        }
    }
}
