IF OBJECT_ID('dbo.Ventas','U') IS NULL
CREATE TABLE dbo.Ventas(
 Id int identity primary key, Clave uniqueidentifier not null unique,
 Fecha datetime2 not null, Cliente nvarchar(150) not null, ClienteId int null references dbo.Cliente(Id),
 Usuario nvarchar(50) not null, Pago nvarchar(30) not null, Estado nvarchar(20) not null,
 AnuladaPor nvarchar(50), AnuladaEl datetime2, Sesion nvarchar(64), Total decimal(19,2) not null);
IF OBJECT_ID('dbo.Detalles','U') IS NULL
CREATE TABLE dbo.Detalles(
 Id int identity primary key, VentaId int not null references dbo.Ventas(Id),
 ProductoId int not null references dbo.Producto(Id), Nombre nvarchar(120) not null,
 Cantidad int not null check(Cantidad>0), Precio decimal(10,2) not null);
IF OBJECT_ID('dbo.Mensajes','U') IS NULL
CREATE TABLE dbo.Mensajes(Id int identity primary key, Sala nvarchar(64) not null,
 Autor nvarchar(60) not null, Texto nvarchar(600) not null, Fecha datetime2 not null);
GO
CREATE OR ALTER PROCEDURE dbo.sp_mover_stock @id int,@cambio int,@hoy date AS
BEGIN
 UPDATE dbo.Producto SET Stock=Stock+@cambio
 WHERE Id=@id AND (@cambio>0 OR (Activo=1 AND FechaVencimiento>=@hoy AND Stock>=-@cambio));
 IF @@ROWCOUNT<>1 THROW 50001,'Verifica existencias, vigencia y estado del producto.',1;
END
GO
IF OBJECT_ID('dbo.Fichas','U') IS NULL
CREATE TABLE dbo.Fichas(
 ProductoId int NOT NULL PRIMARY KEY REFERENCES dbo.Producto(Id) ON DELETE CASCADE,
 Descripcion nvarchar(240), Imagen varbinary(max), Formato nvarchar(max), Revision uniqueidentifier NOT NULL);
GO
IF COL_LENGTH('dbo.Ventas','Motivo') IS NULL ALTER TABLE dbo.Ventas ADD Motivo nvarchar(250) NULL;
IF COL_LENGTH('dbo.Ventas','Operacion') IS NULL ALTER TABLE dbo.Ventas ADD Operacion nvarchar(30) NULL;
IF COL_LENGTH('dbo.Ventas','Recibido') IS NULL ALTER TABLE dbo.Ventas ADD Recibido decimal(19,2) NULL;
IF COL_LENGTH('dbo.Mensajes','Tipo') IS NULL ALTER TABLE dbo.Mensajes ADD Tipo nvarchar(30) NULL;
IF COL_LENGTH('dbo.Mensajes','ProductoId') IS NULL ALTER TABLE dbo.Mensajes ADD ProductoId int NULL;
IF COL_LENGTH('dbo.Mensajes','RolAutor') IS NULL ALTER TABLE dbo.Mensajes ADD RolAutor nvarchar(30) NULL;
IF OBJECT_ID('dbo.Kardex','U') IS NULL
CREATE TABLE dbo.Kardex(Id int identity primary key,Fecha datetime2 not null,ProductoId int not null,
Producto nvarchar(120) not null,Usuario nvarchar(50) not null,Tipo nvarchar(40) not null,
Cambio int not null,Saldo int not null,ClaveVenta uniqueidentifier null);

GO
IF OBJECT_ID('dbo.EventosPedido','U') IS NULL
CREATE TABLE dbo.EventosPedido (Id int IDENTITY PRIMARY KEY, VentaId int NOT NULL, Estado nvarchar(max) NOT NULL, Usuario nvarchar(max) NOT NULL, Fecha datetime2 NOT NULL);
GO
CREATE OR ALTER PROCEDURE dbo.sp_editar_producto
    @Id int, @Codigo nvarchar(20), @Nombre nvarchar(120), @Precio decimal(10,2),
    @StockEsperado int, @FechaVencimiento date, @Activo bit,
    @CategoriaProductoId int, @ProveedorId int
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaVencimiento IS NULL OR @FechaVencimiento < CONVERT(date,DATEADD(hour,-5,GETUTCDATE())) OR @Precio <= 0
        THROW 50003, 'Revisa la fecha de vencimiento y el precio.', 1;

    UPDATE dbo.Producto
    SET Codigo = @Codigo, Nombre = @Nombre, Precio = @Precio,
        FechaVencimiento = @FechaVencimiento, Activo = @Activo,
        CategoriaProductoId = @CategoriaProductoId, ProveedorId = @ProveedorId
    WHERE Id = @Id AND Stock = @StockEsperado;

    IF @@ROWCOUNT = 0
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Producto WHERE Id = @Id)
            THROW 50004, 'Producto inexistente.', 1;
        THROW 50005, 'Las existencias cambiaron. Recarga antes de editar.', 1;
    END
END
GO
CREATE OR ALTER PROCEDURE dbo.sp_dar_baja_producto @Id int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Producto SET Activo = 0 WHERE Id = @Id;
    IF @@ROWCOUNT = 0 THROW 50004, 'Producto inexistente.', 1;
END
