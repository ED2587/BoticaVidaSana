CREATE OR ALTER PROCEDURE dbo.sp_agregar_producto
    @Codigo NVARCHAR(20),
    @Nombre NVARCHAR(120),
    @Precio DECIMAL(10,2),
    @Stock INT,
    @FechaVencimiento DATE,
    @Activo BIT,
    @CategoriaProductoId INT,
    @ProveedorId INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Stock IS NULL OR @Stock NOT BETWEEN 0 AND 250
        THROW 50002, 'Las existencias iniciales deben estar entre 0 y 250.', 1;
    IF @FechaVencimiento IS NULL OR @FechaVencimiento < CONVERT(date,DATEADD(hour,-5,GETUTCDATE())) OR @Precio <= 0
        THROW 50003, 'Revisa la fecha de vencimiento y el precio.', 1;
    INSERT INTO Producto (Codigo, Nombre, Precio, Stock, FechaVencimiento, Activo, CategoriaProductoId, ProveedorId)
    VALUES (@Codigo, @Nombre, @Precio, @Stock, @FechaVencimiento, @Activo, @CategoriaProductoId, @ProveedorId);
END;
