using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Controllers
{
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ProductoRepository _productoRepository;

        public ProductosController(AppDbContext context, ProductoRepository productoRepository)
        {
            _context = context;
            _productoRepository = productoRepository;
        }

        // GET: Productos
        public async Task<IActionResult> Index(string? texto, int page = 1)
        {
            const int pageSize = 8;
            page = Math.Max(1, page);
            var (productos, totalRegistros) = await _productoRepository.ObtenerProductosPaginadosSP(page, pageSize, texto);
            ViewBag.Texto = texto;
            ViewBag.PaginaActual = page;
            ViewBag.TotalPaginas = Math.Max(1, (int)Math.Ceiling((double)totalRegistros / pageSize));
            ViewBag.TotalRegistros = totalRegistros;
            return View(productos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var producto = await _context.Productos.Include(x => x.Categoria).Include(x => x.Proveedor)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
        public async Task<IActionResult> Create()
        {
            await CargarListas();
            return View(new Producto { FechaVencimiento = Reloj.Ahora.Date.AddYears(1), Activo = true });
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,Nombre,Precio,Stock,FechaVencimiento,Activo,CategoriaProductoId,ProveedorId")] Producto producto)
        {
            await ValidarProducto(producto, true);
            if (!ModelState.IsValid)
            {
                await CargarListas(producto.CategoriaProductoId, producto.ProveedorId);
                return View(producto);
            }

            try
            {
                await _productoRepository.AgregarProductoSP(producto);
                TempData["Mensaje"] = "Producto registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                ModelState.AddModelError(nameof(producto.Codigo), "Ya existe un producto con ese código.");
                await CargarListas(producto.CategoriaProductoId, producto.ProveedorId);
                return View(producto);
            }
        }

        [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();
            await CargarListas(producto.CategoriaProductoId, producto.ProveedorId);
            return View(producto);
        }

        [HttpPost]
        [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Codigo,Nombre,Precio,Stock,FechaVencimiento,Activo,CategoriaProductoId,ProveedorId")] Producto producto)
        {
            if (id != producto.Id) return NotFound();
            await ValidarProducto(producto, false);
            if (ModelState.IsValid)
            {
                try
                {
                    await _productoRepository.EditarProductoSP(producto);
                    TempData["Mensaje"] = "Producto actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (SqlException ex) when (ex.Number == 50004)
                {
                    return NotFound();
                }
                catch (SqlException ex) when (ex.Number == 50005)
                {
                    ModelState.AddModelError(nameof(producto.Stock), "La cantidad disponible cambió. Recarga antes de editar.");
                }
                catch (SqlException ex) when (ex.Number is 2601 or 2627)
                {
                    ModelState.AddModelError(nameof(producto.Codigo), "Ya existe un producto con ese código.");
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    ModelState.AddModelError(string.Empty, "La categoría o el proveedor cambió. Vuelve a seleccionarlos.");
                }
                catch (SqlException ex) when (ex.Number == 50003)
                {
                    ModelState.AddModelError(nameof(producto.FechaVencimiento), "Revisa la fecha de vencimiento y el precio.");
                }
            }

            await CargarListas(producto.CategoriaProductoId, producto.ProveedorId);
            return View(producto);
        }

        [Authorize(Roles = "ADMINISTRADOR")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var producto = await _context.Productos.Include(x => x.Categoria).Include(x => x.Proveedor)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "ADMINISTRADOR")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _productoRepository.DarBajaProductoSP(id);
                TempData["Mensaje"] = "Producto dado de baja correctamente.";
            }
            catch (SqlException ex) when (ex.Number == 50004)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task ValidarProducto(Producto producto, bool alta)
        {
            foreach(var error in Reglas.ValidarProducto(producto,alta))
                ModelState.AddModelError(error.MemberNames.First(),error.ErrorMessage!);
            if (!await _context.Categorias.AnyAsync(c=>c.Id==producto.CategoriaProductoId))
                ModelState.AddModelError("CategoriaProductoId","Selecciona una categoría existente.");
            if (!await _context.Proveedores.AnyAsync(c=>c.Id==producto.ProveedorId))
                ModelState.AddModelError("ProveedorId","Selecciona un proveedor existente.");
        }

        private async Task CargarListas(int? categoriaId = null, int? proveedorId = null)
        {
            ViewData["CategoriaProductoId"] = new SelectList(await _context.Categorias.OrderBy(x => x.Nombre).ToListAsync(), "Id", "Nombre", categoriaId);
            ViewData["ProveedorId"] = new SelectList(await _context.Proveedores.OrderBy(x => x.RazonSocial).ToListAsync(), "Id", "RazonSocial", proveedorId);
        }
    }
}
