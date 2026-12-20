using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BoticaVidaSana_CSharp.Controllers;

public partial class ProductosApiController
{
    [Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Producto producto, [FromServices] ProductoRepository repo)
    {
        var error = Reglas.ValidarProducto(producto, true).FirstOrDefault();
        if (error != null) return BadRequest(error.ErrorMessage);
        try
        {
            await repo.AgregarProductoSP(producto);
            return Ok(new { producto.Codigo });
        }
        catch (SqlException)
        {
            return Conflict("Verifica código, categoría y proveedor.");
        }
    }
}
