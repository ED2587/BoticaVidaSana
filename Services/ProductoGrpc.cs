using BoticaVidaSana_CSharp.Grpc;
using BoticaVidaSana_CSharp.Data;
using BoticaVidaSana_CSharp.Models;
using BoticaVidaSana_CSharp.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Grpc.Core;
using System.ComponentModel.DataAnnotations;
namespace BoticaVidaSana_CSharp.Services;

[Authorize(Roles = "ADMINISTRADOR,FARMACEUTICO")]
public class ProductoGrpc : ProductoService.ProductoServiceBase
{
    readonly AppDbContext db;
    readonly ProductoRepository repo;
    public ProductoGrpc(AppDbContext db, ProductoRepository repo) { this.db = db; this.repo = repo; }
    public override async Task<Resultado> ObtenerProducto(Consulta c, ServerCallContext context)
    {
        var p = await db.Productos.SingleOrDefaultAsync(x => x.Codigo == c.Codigo)
            ?? throw new RpcException(new Status(StatusCode.NotFound, "Código inexistente"));
        return new Resultado { Id = p.Id, Nombre = p.Nombre, Stock = p.Stock, Centimos = (long)(p.Precio * 100) };
    }
    public override async Task<Resultado> CrearProducto(Alta a, ServerCallContext context)
    {
        var p = new Producto
        {
            Codigo = a.Codigo,
            Nombre = a.Nombre,
            Stock = a.Stock,
            Precio = a.Centimos / 100m,
            CategoriaProductoId = a.Categoria,
            ProveedorId = a.Proveedor
        };
        if (!DateTime.TryParseExact(a.Vence, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var vence)
            || !Validator.TryValidateObject(p, new ValidationContext(p), null, true))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Verifica los datos"));
        p.FechaVencimiento = vence;
        var error=Reglas.ValidarProducto(p,true).FirstOrDefault();
        if(error!=null)throw new RpcException(new Status(StatusCode.InvalidArgument,error.ErrorMessage!));
        try { await repo.AgregarProductoSP(p); }
        catch (Microsoft.Data.SqlClient.SqlException) { throw new RpcException(new Status(StatusCode.InvalidArgument, "Verifica código y referencias")); }
        return await ObtenerProducto(new Consulta { Codigo = a.Codigo }, context);
    }
}
