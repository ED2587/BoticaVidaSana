using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Controllers;

[Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO,CAJERO")]
public class GestionController : Controller
{
    readonly AppDbContext db;
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="ADMINISTRADOR")]
    public async Task<IActionResult> Completar()
    {
        int nuevos = await CatalogoInicial.Completar(db);
        TempData["Mensaje"] = $"Se agregaron {nuevos} productos. Se conservaron los códigos existentes.";
        return RedirectToAction("Index", "Productos");
    }
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
    public async Task<IActionResult> Existencias(string? filtro, string? texto, int pagina = 1)
    {
        var hoy = Reloj.Ahora.Date;
        var q = db.Productos.AsNoTracking().Include(p => p.Categoria).Include(p => p.Proveedor).AsQueryable();
        if (texto != null) q = q.Where(p => p.Nombre.Contains(texto) || p.Categoria!.Nombre.Contains(texto) || p.Proveedor!.RazonSocial.Contains(texto));
        q = filtro switch
        {
            "Bajo" => q.Where(p => p.Stock <= 10),
            "Vencidos" => q.Where(p => p.FechaVencimiento < hoy),
            "Próximos" => q.Where(p => p.FechaVencimiento >= hoy && p.FechaVencimiento <= hoy.AddDays(60)),
            _ => q
        };
        var total = await q.CountAsync();
        var paginas = Math.Max(1, (total + 9) / 10);
        pagina = Math.Clamp(pagina, 1, paginas);
        ViewBag.Total = total;
        ViewBag.Paginas = paginas;
        ViewBag.Actual = pagina;
        return View(await q.OrderBy(p => p.FechaVencimiento).ThenBy(p => p.Id).Skip((pagina - 1) * 10).Take(10).ToListAsync());
    }
    public GestionController(AppDbContext db) => this.db = db;

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
    public async Task<IActionResult> Reponer([FromServices] VentaRepository repo, int id, int cantidad)
    {
        if (!ModelState.IsValid || !Reglas.IngresoValido(cantidad))
        {
            TempData["Error"]=Reglas.ErrorIngreso;
            return RedirectToAction("Edit","Productos",new{id});
        }
        try { await repo.Reponer(id, cantidad,User.Identity!.Name!); TempData["Mensaje"] = $"Ingreso registrado. Se sumaron {cantidad} unidades."; }
        catch (Microsoft.Data.SqlClient.SqlException) { TempData["Error"] = "No se pudo ingresar esa cantidad."; }
        return RedirectToAction("Index", "Productos");
    }

    [Authorize(Roles = "ADMINISTRADOR")]
    public async Task<IActionResult> Index()
    {
        ViewBag.Usuarios = await db.Usuarios.ToListAsync();
        ViewBag.Proveedores = await db.Proveedores.ToListAsync();
        ViewBag.Categorias = await db.Categorias.ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "ADMINISTRADOR")]
    public async Task<IActionResult> Guardar(string tipo, int id, string? nombre, string? dato, string? correo,
        string? telefono, string? clave, string? rol, bool activo, bool eliminar, [FromServices] IPasswordHasher<Usuario> hash)
    {
        nombre = nombre?.Trim();
        if (string.IsNullOrWhiteSpace(nombre) || !nombre.Any(char.IsLetter)) return Error("El nombre debe incluir letras.");
        if (tipo == "categoria")
        {
            var x = id == 0 ? new CategoriaProducto() : await db.Categorias.FindAsync(id);
            if (x == null) return NotFound();
            x.Nombre = nombre; x.Descripcion = dato;
            if (eliminar) db.Remove(x);
            else if (!TryValidateModel(x)) return Error("Verifica la categoría.");
            else if (id == 0) db.Add(x);
        }
        else if (tipo == "proveedor")
        {
            var x = id == 0 ? new Proveedor() : await db.Proveedores.FindAsync(id);
            if (x == null) return NotFound();
            x.RazonSocial = nombre; x.Ruc = dato ?? ""; x.Correo = correo; x.Telefono = telefono;
            if (eliminar) db.Remove(x);
            else if (!TryValidateModel(x)) return Error("Revisa RUC, razón social, teléfono y correo.");
            else if (id == 0) db.Add(x);
        }
        else if (tipo == "usuario")
        {
            var x = id == 0 ? new Usuario() : await db.Usuarios.FindAsync(id);
            if (x == null) return NotFound();
            if (x.Username == User.Identity!.Name && (!activo || rol != "ADMINISTRADOR" || nombre != x.Username))
                return Error("Mantén activa tu cuenta de administrador.");
            if (rol is not ("ADMINISTRADOR" or "FARMACEUTICO" or "CAJERO") || nombre.Length > 50)
                return Error("Verifica usuario y rol.");
            x.Username = nombre; x.Rol = rol; x.Estado = activo;
            if (id == 0 || clave != null)
            {
                if (clave == null || clave.Length < 8) return Error("La clave requiere 8 caracteres como mínimo.");
                x.PasswordHash = hash.HashPassword(x, clave);
            }
            if (id == 0) db.Add(x);
        }
        else return BadRequest();
        try { await db.SaveChangesAsync(); TempData["Mensaje"] = "Cambios guardados."; }
        catch (DbUpdateException) { return Error("Dato duplicado o registro asociado a productos."); }
        return RedirectToAction(nameof(Index));
    }
    IActionResult Error(string mensaje) { TempData["Error"] = mensaje; return RedirectToAction(nameof(Index)); }
}
