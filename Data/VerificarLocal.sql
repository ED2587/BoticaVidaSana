-- Ejecutar en la base de desarrollo tras el primer arranque.
-- Verifica las tablas y prueba el procedimiento sin dejar cambios de stock.
SET XACT_ABORT ON;
IF DB_NAME() <> N'BoticaVidaSana' THROW 51000,'Selecciona la base BoticaVidaSana.',1;
IF OBJECT_ID('dbo.Ventas') IS NULL OR OBJECT_ID('dbo.Detalles') IS NULL OR OBJECT_ID('dbo.Mensajes') IS NULL
 THROW 51001,'Faltan tablas. Abre la aplicación primero.',1;
BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @hoy date=DATEADD(hour,-5,GETUTCDATE()), @id int, @stock int;
 SELECT TOP 1 @id=Id,@stock=Stock FROM dbo.Producto WITH(UPDLOCK)
 WHERE Activo=1 AND Stock>0 AND FechaVencimiento>=@hoy ORDER BY Id;
 IF @id IS NULL THROW 51002,'Falta un producto con stock y vigente.',1;
 EXEC dbo.sp_mover_stock @id,-1,@hoy;
 IF (SELECT Stock FROM dbo.Producto WHERE Id=@id)<>@stock-1 THROW 51003,'Revisar descuento.',1;
 EXEC dbo.sp_mover_stock @id,1,@hoy;
 IF (SELECT Stock FROM dbo.Producto WHERE Id=@id)<>@stock THROW 51004,'Revisar devolución.',1;
 ROLLBACK;
 PRINT 'Prueba correcta. Se revirtieron los movimientos de prueba.';
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK;
 THROW;
END CATCH;
