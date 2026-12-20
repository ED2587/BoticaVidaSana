using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index(string? texto, int page = 1)
        {
            const int pageSize = 8;
            var consulta = _context.Clientes.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(texto))
            {
                texto = texto.Trim();
                consulta = consulta.Where(x => x.Dni.Contains(texto) || x.Nombres.Contains(texto) || x.Apellidos.Contains(texto));
            }

            var totalRegistros = await consulta.CountAsync();
            var clientes = await consulta.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres)
                .Skip((Math.Max(1, page) - 1) * pageSize).Take(pageSize).ToListAsync();
            ViewBag.Texto = texto;
            ViewBag.PaginaActual = Math.Max(1, page);
            ViewBag.TotalPaginas = Math.Max(1, (int)Math.Ceiling((double)totalRegistros / pageSize));
            ViewBag.TotalRegistros = totalRegistros;
            return View(clientes);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.FirstOrDefaultAsync(x => x.Id == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        public IActionResult Create() => View(new Cliente());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Dni,Nombres,Apellidos,Direccion,Telefono,Correo,Estado")] Cliente cliente)
        {
            if (ModelState.IsValid && await _context.Clientes.AnyAsync(x=>x.Dni==cliente.Dni && x.Id!=cliente.Id))
                ModelState.AddModelError(nameof(cliente.Dni),"Ya hay un cliente con ese DNI.");
            if (!ModelState.IsValid) return View(cliente);
            _context.Add(cliente);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Cliente registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(cliente.Dni), "Ya existe un cliente con ese DNI.");
                return View(cliente);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Dni,Nombres,Apellidos,Direccion,Telefono,Correo,Estado")] Cliente cliente)
        {
            if (id != cliente.Id || !await _context.Clientes.AnyAsync(x=>x.Id==id)) return NotFound();
            if (ModelState.IsValid && await _context.Clientes.AnyAsync(x=>x.Dni==cliente.Dni && x.Id!=cliente.Id))
                ModelState.AddModelError(nameof(cliente.Dni),"Ya hay un cliente con ese DNI.");
            if (!ModelState.IsValid) return View(cliente);
            _context.Update(cliente);
            try
            {
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Cliente actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(nameof(cliente.Dni), "No se pudo guardar el cliente. Verifica que el DNI no esté repetido.");
                return View(cliente);
            }
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.FirstOrDefaultAsync(x => x.Id == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "ADMINISTRADOR")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                if (await _context.Ventas.AnyAsync(v => v.ClienteId == id)) { cliente.Estado = false; await _context.SaveChangesAsync(); TempData["Mensaje"] = "Cliente con ventas conservado como inactivo."; return RedirectToAction(nameof(Index)); }
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = "Cliente eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
