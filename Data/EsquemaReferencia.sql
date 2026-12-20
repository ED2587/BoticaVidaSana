CREATE TABLE [CategoriaProducto] (
    [Id] int NOT NULL IDENTITY,
    [Nombre] nvarchar(80) NOT NULL,
    [Descripcion] nvarchar(200) NULL,
    CONSTRAINT [PK_CategoriaProducto] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Cliente] (
    [Id] int NOT NULL IDENTITY,
    [Dni] nvarchar(450) NOT NULL,
    [Nombres] nvarchar(60) NOT NULL,
    [Apellidos] nvarchar(60) NOT NULL,
    [Direccion] nvarchar(100) NULL,
    [Telefono] nvarchar(max) NOT NULL,
    [Correo] nvarchar(80) NULL,
    [Estado] bit NOT NULL,
    CONSTRAINT [PK_Cliente] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Kardex] (
    [Id] int NOT NULL IDENTITY,
    [Fecha] datetime2 NOT NULL,
    [ProductoId] int NOT NULL,
    [Producto] nvarchar(max) NOT NULL,
    [Usuario] nvarchar(max) NOT NULL,
    [Tipo] nvarchar(max) NOT NULL,
    [Cambio] int NOT NULL,
    [Saldo] int NOT NULL,
    [ClaveVenta] uniqueidentifier NULL,
    CONSTRAINT [PK_Kardex] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Mensajes] (
    [Id] int NOT NULL IDENTITY,
    [Tipo] nvarchar(max) NULL,
    [ProductoId] int NULL,
    [Sala] nvarchar(max) NOT NULL,
    [Autor] nvarchar(max) NOT NULL,
    [Texto] nvarchar(max) NOT NULL,
    [Fecha] datetime2 NOT NULL,
    CONSTRAINT [PK_Mensajes] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Proveedor] (
    [Id] int NOT NULL IDENTITY,
    [Ruc] nvarchar(450) NOT NULL,
    [RazonSocial] nvarchar(120) NOT NULL,
    [Correo] nvarchar(120) NULL,
    [Telefono] nvarchar(20) NULL,
    CONSTRAINT [PK_Proveedor] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Usuario] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(400) NOT NULL,
    [Rol] nvarchar(30) NOT NULL,
    [Estado] bit NOT NULL,
    CONSTRAINT [PK_Usuario] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Ventas] (
    [Id] int NOT NULL IDENTITY,
    [Clave] uniqueidentifier NOT NULL,
    [Fecha] datetime2 NOT NULL,
    [Cliente] nvarchar(max) NOT NULL,
    [ClienteId] int NULL,
    [Usuario] nvarchar(max) NOT NULL,
    [Pago] nvarchar(max) NOT NULL,
    [Estado] nvarchar(max) NOT NULL,
    [Motivo] nvarchar(max) NULL,
    [Operacion] nvarchar(max) NULL,
    [Recibido] decimal(19,2) NULL,
    [AnuladaPor] nvarchar(max) NULL,
    [AnuladaEl] datetime2 NULL,
    [Sesion] nvarchar(max) NULL,
    [Total] decimal(19,2) NOT NULL,
    CONSTRAINT [PK_Ventas] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Ventas_Cliente_ClienteId] FOREIGN KEY ([ClienteId]) REFERENCES [Cliente] ([Id])
);
GO


CREATE TABLE [Producto] (
    [Id] int NOT NULL IDENTITY,
    [Codigo] nvarchar(20) NOT NULL,
    [Nombre] nvarchar(120) NOT NULL,
    [Precio] decimal(10,2) NOT NULL,
    [Stock] int NOT NULL,
    [FechaVencimiento] datetime2 NOT NULL,
    [Activo] bit NOT NULL,
    [CategoriaProductoId] int NOT NULL,
    [ProveedorId] int NOT NULL,
    CONSTRAINT [PK_Producto] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Producto_CategoriaProducto_CategoriaProductoId] FOREIGN KEY ([CategoriaProductoId]) REFERENCES [CategoriaProducto] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Producto_Proveedor_ProveedorId] FOREIGN KEY ([ProveedorId]) REFERENCES [Proveedor] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [Detalles] (
    [Id] int NOT NULL IDENTITY,
    [VentaId] int NOT NULL,
    [ProductoId] int NOT NULL,
    [Nombre] nvarchar(max) NOT NULL,
    [Cantidad] int NOT NULL,
    [Precio] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_Detalles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Detalles_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [Producto] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Detalles_Ventas_VentaId] FOREIGN KEY ([VentaId]) REFERENCES [Ventas] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Fichas] (
    [ProductoId] int NOT NULL,
    [Descripcion] nvarchar(240) NULL,
    [Imagen] varbinary(max) NULL,
    [Formato] nvarchar(max) NULL,
    [Revision] uniqueidentifier NOT NULL,
    CONSTRAINT [PK_Fichas] PRIMARY KEY ([ProductoId]),
    CONSTRAINT [FK_Fichas_Producto_ProductoId] FOREIGN KEY ([ProductoId]) REFERENCES [Producto] ([Id]) ON DELETE CASCADE
);
GO


CREATE UNIQUE INDEX [IX_CategoriaProducto_Nombre] ON [CategoriaProducto] ([Nombre]);
GO


CREATE UNIQUE INDEX [IX_Cliente_Dni] ON [Cliente] ([Dni]);
GO


CREATE INDEX [IX_Detalles_ProductoId] ON [Detalles] ([ProductoId]);
GO


CREATE INDEX [IX_Detalles_VentaId] ON [Detalles] ([VentaId]);
GO


CREATE INDEX [IX_Producto_CategoriaProductoId] ON [Producto] ([CategoriaProductoId]);
GO


CREATE UNIQUE INDEX [IX_Producto_Codigo] ON [Producto] ([Codigo]);
GO


CREATE INDEX [IX_Producto_ProveedorId] ON [Producto] ([ProveedorId]);
GO


CREATE UNIQUE INDEX [IX_Proveedor_Ruc] ON [Proveedor] ([Ruc]);
GO


CREATE UNIQUE INDEX [IX_Usuario_Username] ON [Usuario] ([Username]);
GO


CREATE UNIQUE INDEX [IX_Ventas_Clave] ON [Ventas] ([Clave]);
GO


CREATE INDEX [IX_Ventas_ClienteId] ON [Ventas] ([ClienteId]);
GO



