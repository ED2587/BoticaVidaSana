using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BoticaVidaSana_CSharp.Controllers;

public class FichasController : Controller
{
    readonly AppDbContext db;
    public FichasController(AppDbContext db) => this.db=db;

    [HttpGet("/fichas")]
    public async Task<IActionResult> Listar([FromQuery] int[] id)
    {
        if(id.Length>100)return BadRequest("Consulta hasta 100 productos a la vez.");
        var visibles=db.Productos.Where(p=>id.Contains(p.Id));
        if(User.Identity?.IsAuthenticated!=true)
        {
            var hoy=Reloj.Ahora.Date;
            visibles=visibles.Where(p=>p.Activo && p.Stock>0 && p.FechaVencimiento>=hoy);
        }
        return Json(await db.Fichas.Where(f=>visibles.Any(p=>p.Id==f.ProductoId))
            .Select(f=>new{ id=f.ProductoId,f.Descripcion, foto=f.Formato!=null,f.Revision }).ToListAsync());
    }

    [HttpGet("/foto/{id:int}")]
    public async Task<IActionResult> Foto(int id)
    {
        var hoy=Reloj.Ahora.Date;
        if(User.Identity?.IsAuthenticated!=true && !await db.Productos.AnyAsync(p=>p.Id==id && p.Activo && p.Stock>0 && p.FechaVencimiento>=hoy))return NotFound();
        var ficha=await db.Fichas.FindAsync(id);
        if(ficha?.Imagen==null||ficha.Formato==null)return NotFound();
        Response.Headers["X-Content-Type-Options"]="nosniff";
        return File(ficha.Imagen,ficha.Formato);
    }

    [Authorize(Roles="ADMINISTRADOR,FARMACEUTICO"),HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Guardar(int id,string? descripcion,IFormFile? imagen,bool quitar)
    {
        if(!await db.Productos.AnyAsync(p=>p.Id==id))return NotFound();
        IActionResult Volver(string? error=null)
        {
            TempData[error==null?"Mensaje":"Error"]=error??"Se guardó la presentación del producto.";
            return RedirectToAction("Edit","Productos",new{id});
        }
        if(!ModelState.IsValid||descripcion?.Length>240)return Volver("Revisa la descripción y el archivo.");
        var ficha=await db.Fichas.FindAsync(id);
        if(ficha==null){ficha=new Ficha{ProductoId=id};db.Fichas.Add(ficha);}
        if(quitar){ficha.Imagen=null;ficha.Formato=null;}
        else if(imagen!=null)
        {
            if(imagen.Length>2097152)return Volver("La foto supera los 2 MB.");
            using var ms=new MemoryStream();
            await imagen.CopyToAsync(ms);
            var bytes=ms.ToArray();
            string? tipo=bytes.AsSpan().StartsWith(new byte[]{137,80,78,71,13,10,26,10})?"image/png":
                bytes.AsSpan().StartsWith(new byte[]{255,216,255})?"image/jpeg":
                bytes.Length>12 && bytes.AsSpan().StartsWith("RIFF"u8) && bytes.AsSpan(8).StartsWith("WEBP"u8)?"image/webp":null;
            if(tipo==null)return Volver("Selecciona una imagen JPG, PNG o WebP.");
            ficha.Imagen=bytes;
            ficha.Formato=tipo;
        }
        ficha.Descripcion=descripcion?.Trim();
        ficha.Revision=Guid.NewGuid();
        await db.SaveChangesAsync();
        return Volver();
    }
}
