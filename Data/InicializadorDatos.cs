using BoticaVidaSana_CSharp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BoticaVidaSana_CSharp.Data
{
    public static class InicializadorDatos
    {
        public static async Task InicializarAsync(AppDbContext context, IServiceProvider servicios)
        {
            var nueva = await context.Database.EnsureCreatedAsync();
            using var script = new StreamReader(typeof(AppDbContext).Assembly.GetManifestResourceStream("BoticaVidaSana_CSharp.Data.Final.sql")!);
            foreach (var lote in System.Text.RegularExpressions.Regex.Split(await script.ReadToEndAsync(), @"(?m)^GO\r?$"))
                await context.Database.ExecuteSqlRawAsync(lote);
            await CrearProcedimientosAsync(context);
            if (!nueva && await context.Usuarios.AnyAsync()) return;

            if (!await context.Categorias.AnyAsync())
            {
                context.Categorias.AddRange(
                    new CategoriaProducto { Nombre = "Analgésicos", Descripcion = "Dolor, fiebre e inflamación." },
                    new CategoriaProducto { Nombre = "Vitaminas", Descripcion = "Suplementos y cuidado preventivo." },
                    new CategoriaProducto { Nombre = "Respiratorio", Descripcion = "Tos, gripe, congestión y alergias." },
                    new CategoriaProducto { Nombre = "Digestivo", Descripcion = "Acidez, gases y digestión." },
                    new CategoriaProducto { Nombre = "Botiquín", Descripcion = "Primeros auxilios y material médico." });
                await context.SaveChangesAsync();
            }

            if (!await context.Proveedores.AnyAsync())
            {
                context.Proveedores.AddRange(
                    new Proveedor { Ruc = "20601234567", RazonSocial = "Distribuidora Salud Perú SAC", Correo = "ventas@saludperu.com", Telefono = "987654321" },
                    new Proveedor { Ruc = "20555666771", RazonSocial = "FarmaAndina Distribuciones", Correo = "contacto@farmaandina.pe", Telefono = "965112233" },
                    new Proveedor { Ruc = "20444555662", RazonSocial = "Laboratorios Vida Farma", Correo = "pedidos@vidafarma.pe", Telefono = "944778899" });
                await context.SaveChangesAsync();
            }

            await CatalogoInicial.Completar(context);

            if (!await context.Clientes.AnyAsync())
            {
                context.Clientes.AddRange(
                    new Cliente { Dni = "44556677", Nombres = "María Elena", Apellidos = "Quispe Rojas", Telefono = "987111222", Correo = "maria@example.com", Estado = true },
                    new Cliente { Dni = "77889911", Nombres = "José Luis", Apellidos = "Paredes Soto", Telefono = "986333444", Correo = "jose@example.com", Estado = true });
                await context.SaveChangesAsync();
            }

            if (!await context.Usuarios.AnyAsync())
            {
                var hasher = servicios.GetRequiredService<IPasswordHasher<Usuario>>();
                foreach (var (nombre, clave, rol) in new[]
                {
                    ("admin", "admin123", "ADMINISTRADOR"),
                    ("farmaceutico", "farma123", "FARMACEUTICO"),
                    ("cajero", "cajero123", "CAJERO")
                })
                {
                    var usuario = new Usuario { Username = nombre, Rol = rol, Estado = true };
                    usuario.PasswordHash = hasher.HashPassword(usuario, clave);
                    context.Usuarios.Add(usuario);
                }
                await context.SaveChangesAsync();
            }
        }

        private static async Task CrearProcedimientosAsync(AppDbContext context)
        {
            const string listar = @"
CREATE OR ALTER PROCEDURE dbo.sp_listar_productos_paginados
    @page INT = 1,
    @pageSize INT = 8,
    @texto NVARCHAR(120) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @page = CASE WHEN @page < 1 THEN 1 ELSE @page END;
    SET @pageSize = CASE WHEN @pageSize < 1 THEN 8 ELSE @pageSize END;
    SELECT p.Id, p.Codigo, p.Nombre, p.Precio, p.Stock, p.FechaVencimiento,
           p.Activo, p.CategoriaProductoId, c.Nombre AS CategoriaNombre,
           p.ProveedorId, v.RazonSocial AS ProveedorNombre
    FROM Producto p
    INNER JOIN CategoriaProducto c ON c.Id = p.CategoriaProductoId
    INNER JOIN Proveedor v ON v.Id = p.ProveedorId
    WHERE @texto IS NULL OR p.Nombre LIKE N'%' + @texto + N'%' OR p.Codigo LIKE N'%' + @texto + N'%'
    ORDER BY p.Nombre
    OFFSET (@page - 1) * @pageSize ROWS FETCH NEXT @pageSize ROWS ONLY;
    SELECT COUNT(*) FROM Producto p
    WHERE @texto IS NULL OR p.Nombre LIKE N'%' + @texto + N'%' OR p.Codigo LIKE N'%' + @texto + N'%';
END";
            const string agregar = @"
CREATE OR ALTER PROCEDURE dbo.sp_agregar_producto
    @Codigo NVARCHAR(20), @Nombre NVARCHAR(120), @Precio DECIMAL(10,2), @Stock INT,
    @FechaVencimiento DATE, @Activo BIT, @CategoriaProductoId INT, @ProveedorId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Stock IS NULL OR @Stock NOT BETWEEN 0 AND 250
        THROW 50002, 'Las existencias iniciales deben estar entre 0 y 250.', 1;
    IF @FechaVencimiento IS NULL OR @FechaVencimiento < CONVERT(date,DATEADD(hour,-5,GETUTCDATE())) OR @Precio <= 0
        THROW 50003, 'Revisa la fecha de vencimiento y el precio.', 1;
    INSERT INTO Producto (Codigo, Nombre, Precio, Stock, FechaVencimiento, Activo, CategoriaProductoId, ProveedorId)
    VALUES (@Codigo, @Nombre, @Precio, @Stock, @FechaVencimiento, @Activo, @CategoriaProductoId, @ProveedorId);
END";

            await context.Database.ExecuteSqlRawAsync(listar);
            await context.Database.ExecuteSqlRawAsync(agregar);
        }
    }
}
