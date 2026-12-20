using BoticaVidaSana_CSharp.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace BoticaVidaSana_CSharp.Repositories
{
    public class ProductoRepository
    {
        private readonly string _connectionString;

        public ProductoRepository(IConfiguration configuracion)
        {
            _connectionString = configuracion.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("No se configuró DefaultConnection.");
        }

        // Consulta paginada con procedimiento almacenado, siguiendo el ejemplo del curso.
        public async Task<(List<Producto> productos, int totalRegistros)> ObtenerProductosPaginadosSP(int page, int pageSize, string? texto)
        {
            var lista = new List<Producto>();
            var sql = "dbo.sp_listar_productos_paginados";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page", page);
                cmd.Parameters.AddWithValue("@pageSize", pageSize);
                cmd.Parameters.AddWithValue("@texto", string.IsNullOrWhiteSpace(texto) ? DBNull.Value : texto.Trim());
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var categoria = new CategoriaProducto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("CategoriaProductoId")),
                            Nombre = reader.GetString(reader.GetOrdinal("CategoriaNombre"))
                        };
                        var proveedor = new Proveedor
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("ProveedorId")),
                            RazonSocial = reader.GetString(reader.GetOrdinal("ProveedorNombre"))
                        };
                        lista.Add(new Producto
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("Id")),
                            Codigo = reader.GetString(reader.GetOrdinal("Codigo")),
                            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                            Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                            FechaVencimiento = reader.GetDateTime(reader.GetOrdinal("FechaVencimiento")),
                            Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
                            CategoriaProductoId = categoria.Id,
                            Categoria = categoria,
                            ProveedorId = proveedor.Id,
                            Proveedor = proveedor
                        });
                    }

                    await reader.NextResultAsync();
                    var total = await reader.ReadAsync() ? reader.GetInt32(0) : 0;
                    return (lista, total);
                }
            }
        }

        public async Task AgregarProductoSP(Producto producto)
        {
            var sql = "dbo.sp_agregar_producto";
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Codigo", producto.Codigo);
                cmd.Parameters.AddWithValue("@Nombre", producto.Nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.Precio);
                cmd.Parameters.AddWithValue("@Stock", producto.Stock);
                cmd.Parameters.AddWithValue("@FechaVencimiento", producto.FechaVencimiento.Date);
                cmd.Parameters.AddWithValue("@Activo", producto.Activo);
                cmd.Parameters.AddWithValue("@CategoriaProductoId", producto.CategoriaProductoId);
                cmd.Parameters.AddWithValue("@ProveedorId", producto.ProveedorId);
                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task EditarProductoSP(Producto producto)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("dbo.sp_editar_producto", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = producto.Id;
            cmd.Parameters.Add("@Codigo", SqlDbType.NVarChar, 20).Value = producto.Codigo;
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 120).Value = producto.Nombre;
            var precio = cmd.Parameters.Add("@Precio", SqlDbType.Decimal);
            precio.Precision = 10;
            precio.Scale = 2;
            precio.Value = producto.Precio;
            cmd.Parameters.Add("@StockEsperado", SqlDbType.Int).Value = producto.Stock;
            cmd.Parameters.Add("@FechaVencimiento", SqlDbType.Date).Value = producto.FechaVencimiento.Date;
            cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = producto.Activo;
            cmd.Parameters.Add("@CategoriaProductoId", SqlDbType.Int).Value = producto.CategoriaProductoId;
            cmd.Parameters.Add("@ProveedorId", SqlDbType.Int).Value = producto.ProveedorId;
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DarBajaProductoSP(int id)
        {
            await using var conn = new SqlConnection(_connectionString);
            await using var cmd = new SqlCommand("dbo.sp_dar_baja_producto", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
