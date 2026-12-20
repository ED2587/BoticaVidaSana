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
END;
