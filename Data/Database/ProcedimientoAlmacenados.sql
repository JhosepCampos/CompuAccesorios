USE CompuAccesoriosBD;
GO

--==============CATEGORIA==================
CREATE PROCEDURE LISTAR_CATEGORIAS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo
    FROM categoria;
END
GO

CREATE PROCEDURE LISTAR_CATEGORIAS_ACTIVAS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo 
    FROM categoria 
    WHERE activo = 1;
END
GO

CREATE PROCEDURE EXISTE_CATEGORIA_NOMBRE
    @Nombre VARCHAR(100),
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM categoria WHERE nombre = @Nombre)
        SET @Existe = 1;
    ELSE
        SET @Existe = 0;
END
GO

CREATE PROCEDURE INSERTA_CATEGORIA
    @Nombre VARCHAR(100),
    @Activo BIT,
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO categoria (nombre, activo)
    VALUES (@Nombre, @Activo);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_CATEGORIA
    @Id BIGINT,
    @Nombre VARCHAR(100),
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE categoria
    SET nombre = @Nombre,
        activo = @Activo
    WHERE id = @Id;
END
GO

CREATE PROCEDURE OBTENER_CATEGORIA_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo FROM categoria WHERE id = @Id;
END
GO

CREATE PROCEDURE OBTENER_CATEGORIA_POR_NOMBRE
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo FROM categoria WHERE nombre = @Nombre;
END
GO

CREATE PROCEDURE OBTENER_MARCA_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo FROM marca WHERE id = @Id;
END
GO

--==============DETALLE_PEDIDO==================
CREATE PROCEDURE LISTAR_DETALLE_PEDIDO_POR_PEDIDO
    @PedidoId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        dp.id AS Id,
        dp.pedido_id AS PedidoId,
        dp.producto_id AS ProductoId,
        dp.cantidad AS Cantidad,
        dp.precio AS Precio,
        p.sku AS ProductoSku,
        p.nombre AS ProductoNombre,
        p.precio AS ProductoPrecio,
        p.imagen AS ProductoImagen
    FROM detalle_pedido dp
    INNER JOIN producto p ON dp.producto_id = p.id
    WHERE dp.pedido_id = @PedidoId;
END
GO

CREATE PROCEDURE INSERTA_DETALLE_PEDIDO
    @PedidoId BIGINT,
    @ProductoId BIGINT,
    @Cantidad BIGINT,
    @Precio DECIMAL(10, 2),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO detalle_pedido (pedido_id, producto_id, cantidad, precio)
    VALUES (@PedidoId, @ProductoId, @Cantidad, @Precio);

    SET @Id = SCOPE_IDENTITY();
END
GO

--==============DETALLE_VENTA==================
CREATE PROCEDURE LISTAR_DETALLE_VENTA_POR_VENTA
    @VentaId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        dv.id AS Id,
        dv.venta_id AS VentaId,
        dv.producto_id AS ProductoId,
        dv.cantidad AS Cantidad,
        dv.precio AS Precio,
        p.sku AS ProductoSku,
        p.nombre AS ProductoNombre,
        p.precio AS ProductoPrecio,
        p.imagen AS ProductoImagen
    FROM detalle_venta dv
    INNER JOIN producto p ON dv.producto_id = p.id
    WHERE dv.venta_id = @VentaId;
END
GO

CREATE PROCEDURE INSERTA_DETALLE_VENTA
    @VentaId BIGINT,
    @ProductoId BIGINT,
    @Cantidad BIGINT,
    @Precio DECIMAL(10, 2),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO detalle_venta (venta_id, producto_id, cantidad, precio)
    VALUES (@VentaId, @ProductoId, @Cantidad, @Precio);

    SET @Id = SCOPE_IDENTITY();
END
GO


--==============INVENTARIO==================
CREATE PROCEDURE LISTAR_INVENTARIO
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        i.producto_id AS ProductoId,
        i.stock_fisico AS StockFisico,
        i.reservado AS Reservado,
        p.sku AS ProductoSku,
        p.nombre AS ProductoNombre,
        p.precio AS ProductoPrecio,
        p.stock_minimo AS ProductoStockMinimo,
        p.activo AS ProductoActivo,
        p.imagen AS ProductoImagen
    FROM inventario i
    INNER JOIN producto p ON i.producto_id = p.id;
END
GO

CREATE PROCEDURE OBTENER_INVENTARIO_POR_PRODUCTO_ID
    @ProductoId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        i.producto_id AS ProductoId,
        i.stock_fisico AS StockFisico,
        i.reservado AS Reservado,
        p.sku AS ProductoSku,
        p.nombre AS ProductoNombre,
        p.precio AS ProductoPrecio,
        p.stock_minimo AS ProductoStockMinimo,
        p.activo AS ProductoActivo,
        p.imagen AS ProductoImagen
    FROM inventario i
    INNER JOIN producto p ON i.producto_id = p.id
    WHERE i.producto_id = @ProductoId;
END
GO

CREATE PROCEDURE OBTENER_INVENTARIO_CON_BLOQUEO
    @ProductoId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        i.producto_id AS ProductoId,
        i.stock_fisico AS StockFisico,
        i.reservado AS Reservado,
        p.sku AS ProductoSku,
        p.nombre AS ProductoNombre,
        p.precio AS ProductoPrecio,
        p.stock_minimo AS ProductoStockMinimo,
        p.activo AS ProductoActivo,
        p.imagen AS ProductoImagen
    FROM inventario i WITH (UPDLOCK, ROWLOCK)
    INNER JOIN producto p ON i.producto_id = p.id
    WHERE i.producto_id = @ProductoId;
END
GO

CREATE PROCEDURE GUARDAR_INVENTARIO
    @ProductoId BIGINT,
    @StockFisico BIGINT,
    @Reservado BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM inventario WHERE producto_id = @ProductoId)
    BEGIN
        UPDATE inventario
        SET stock_fisico = @StockFisico,
            reservado = @Reservado
        WHERE producto_id = @ProductoId;
    END
    ELSE
    BEGIN
        INSERT INTO inventario (producto_id, stock_fisico, reservado)
        VALUES (@ProductoId, @StockFisico, @Reservado);
    END
END
GO

--==============MARCA==================
CREATE PROCEDURE LISTAR_MARCAS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo
    FROM marca;
END
GO

CREATE PROCEDURE LISTAR_MARCAS_ACTIVAS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo 
    FROM marca 
    WHERE activo = 1;
END
GO

CREATE PROCEDURE OBTENER_MARCA_POR_NOMBRE
    @Nombre VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre, activo AS Activo FROM marca WHERE nombre = @Nombre;
END
GO

CREATE PROCEDURE EXISTE_MARCA_NOMBRE
    @Nombre VARCHAR(100),
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM marca WHERE nombre = @Nombre)
        SET @Existe = 1;
    ELSE
        SET @Existe = 0;
END
GO

CREATE PROCEDURE INSERTA_MARCA
    @Nombre VARCHAR(100),
    @Activo BIT,
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO marca (nombre, activo)
    VALUES (@Nombre, @Activo);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_MARCA
    @Id BIGINT,
    @Nombre VARCHAR(100),
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE marca
    SET nombre = @Nombre,
        activo = @Activo
    WHERE id = @Id;
END
GO

--==============MOVIMIENTO_INVENTARIO==================
CREATE PROCEDURE INSERTA_MOVIMIENTO_INVENTARIO
    @ProductoId BIGINT,
    @UsuarioId BIGINT = NULL,
    @Tipo VARCHAR(20),
    @Cantidad BIGINT,
    @Motivo VARCHAR(200),
    @Fecha DATETIME,
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO movimientos_inventario (producto_id, usuario_id, tipo, cantidad, motivo, fecha)
    VALUES (@ProductoId, @UsuarioId, @Tipo, @Cantidad, @Motivo, @Fecha);

    SET @Id = SCOPE_IDENTITY();
END
GO

--==============PEDIDO==================
CREATE PROCEDURE OBTENER_PEDIDO_POR_CLIENTE_TOKEN
    @ClienteId BIGINT,
    @Token VARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.cliente_id AS ClienteId, p.token AS Token,
        p.fecha AS Fecha, p.vence AS Vence, p.estado AS Estado, p.total AS Total,
        u.nombre AS ClienteNombre, u.correo AS ClienteCorreo, u.activo AS ClienteActivo
    FROM pedido p
    INNER JOIN usuario u ON p.cliente_id = u.id
    WHERE p.cliente_id = @ClienteId AND p.token = @Token;
END
GO

CREATE PROCEDURE OBTENER_PEDIDO_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.cliente_id AS ClienteId, p.token AS Token,
        p.fecha AS Fecha, p.vence AS Vence, p.estado AS Estado, p.total AS Total,
        u.nombre AS ClienteNombre, u.correo AS ClienteCorreo, u.activo AS ClienteActivo
    FROM pedido p
    INNER JOIN usuario u ON p.cliente_id = u.id
    WHERE p.id = @Id;
END
GO

CREATE PROCEDURE LISTAR_PEDIDOS_POR_CLIENTE
    @ClienteId BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.cliente_id AS ClienteId, p.token AS Token,
        p.fecha AS Fecha, p.vence AS Vence, p.estado AS Estado, p.total AS Total,
        u.nombre AS ClienteNombre, u.correo AS ClienteCorreo, u.activo AS ClienteActivo
    FROM pedido p
    INNER JOIN usuario u ON p.cliente_id = u.id
    WHERE p.cliente_id = @ClienteId
    ORDER BY p.id DESC;
END
GO

CREATE PROCEDURE LISTAR_TODOS_PEDIDOS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.cliente_id AS ClienteId, p.token AS Token,
        p.fecha AS Fecha, p.vence AS Vence, p.estado AS Estado, p.total AS Total,
        u.nombre AS ClienteNombre, u.correo AS ClienteCorreo, u.activo AS ClienteActivo
    FROM pedido p
    INNER JOIN usuario u ON p.cliente_id = u.id
    ORDER BY p.id DESC;
END
GO

CREATE PROCEDURE INSERTA_PEDIDO
    @ClienteId BIGINT,
    @Token VARCHAR(64),
    @Fecha DATETIME,
    @Vence DATETIME,
    @Estado VARCHAR(25),
    @Total DECIMAL(10, 2),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO pedido (cliente_id, token, fecha, vence, estado, total)
    VALUES (@ClienteId, @Token, @Fecha, @Vence, @Estado, @Total);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_PEDIDO
    @Id BIGINT,
    @Estado VARCHAR(25)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE pedido
    SET estado = @Estado
    WHERE id = @Id;
END
GO

--==============PRODUCTO==================
CREATE PROCEDURE LISTAR_PRODUCTOS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.sku AS Sku, p.nombre AS Nombre, p.descripcion AS Descripcion,
        p.categoria_id AS CategoriaId, p.marca_id AS MarcaId, p.precio AS Precio,
        p.stock_minimo AS StockMinimo, p.activo AS Activo, p.imagen AS Imagen,
        c.nombre AS CategoriaNombre, c.activo AS CategoriaActivo,
        m.nombre AS MarcaNombre, m.activo AS MarcaActivo
    FROM producto p
    INNER JOIN categoria c ON p.categoria_id = c.id
    INNER JOIN marca m ON p.marca_id = m.id;
END
GO

CREATE PROCEDURE LISTAR_PRODUCTOS_ACTIVOS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.sku AS Sku, p.nombre AS Nombre, p.descripcion AS Descripcion,
        p.categoria_id AS CategoriaId, p.marca_id AS MarcaId, p.precio AS Precio,
        p.stock_minimo AS StockMinimo, p.activo AS Activo, p.imagen AS Imagen,
        c.nombre AS CategoriaNombre, c.activo AS CategoriaActivo,
        m.nombre AS MarcaNombre, m.activo AS MarcaActivo
    FROM producto p
    INNER JOIN categoria c ON p.categoria_id = c.id
    INNER JOIN marca m ON p.marca_id = m.id
    WHERE p.activo = 1;
END
GO

CREATE PROCEDURE OBTENER_PRODUCTO_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.sku AS Sku, p.nombre AS Nombre, p.descripcion AS Descripcion,
        p.categoria_id AS CategoriaId, p.marca_id AS MarcaId, p.precio AS Precio,
        p.stock_minimo AS StockMinimo, p.activo AS Activo, p.imagen AS Imagen,
        c.nombre AS CategoriaNombre, c.activo AS CategoriaActivo,
        m.nombre AS MarcaNombre, m.activo AS MarcaActivo
    FROM producto p
    INNER JOIN categoria c ON p.categoria_id = c.id
    INNER JOIN marca m ON p.marca_id = m.id
    WHERE p.id = @Id;
END
GO

CREATE PROCEDURE OBTENER_PRODUCTO_POR_SKU
    @Sku VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        p.id AS Id, p.sku AS Sku, p.nombre AS Nombre, p.descripcion AS Descripcion,
        p.categoria_id AS CategoriaId, p.marca_id AS MarcaId, p.precio AS Precio,
        p.stock_minimo AS StockMinimo, p.activo AS Activo, p.imagen AS Imagen,
        c.nombre AS CategoriaNombre, c.activo AS CategoriaActivo,
        m.nombre AS MarcaNombre, m.activo AS MarcaActivo
    FROM producto p
    INNER JOIN categoria c ON p.categoria_id = c.id
    INNER JOIN marca m ON p.marca_id = m.id
    WHERE p.sku = @Sku;
END
GO

CREATE PROCEDURE EXISTE_PRODUCTO_SKU
    @Sku VARCHAR(20),
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM producto WHERE sku = @Sku)
        SET @Existe = 1;
    ELSE
        SET @Existe = 0;
END
GO

CREATE PROCEDURE INSERTA_PRODUCTO
    @Sku VARCHAR(20),
    @Nombre VARCHAR(120),
    @Descripcion VARCHAR(600),
    @CategoriaId BIGINT,
    @MarcaId BIGINT,
    @Precio DECIMAL(10, 2),
    @StockMinimo BIGINT,
    @Activo BIT,
    @Imagen VARCHAR(500),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO producto (sku, nombre, descripcion, categoria_id, marca_id, precio, stock_minimo, activo, imagen)
    VALUES (@Sku, @Nombre, @Descripcion, @CategoriaId, @MarcaId, @Precio, @StockMinimo, @Activo, @Imagen);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_PRODUCTO
    @Id BIGINT,
    @Sku VARCHAR(20),
    @Nombre VARCHAR(120),
    @Descripcion VARCHAR(600),
    @CategoriaId BIGINT,
    @MarcaId BIGINT,
    @Precio DECIMAL(10, 2),
    @StockMinimo BIGINT,
    @Activo BIT,
    @Imagen VARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE producto
    SET sku = @Sku,
        nombre = @Nombre,
        descripcion = @Descripcion,
        categoria_id = @CategoriaId,
        marca_id = @MarcaId,
        precio = @Precio,
        stock_minimo = @StockMinimo,
        activo = @Activo,
        imagen = @Imagen
    WHERE id = @Id;
END
GO

--==============ROL==================
CREATE PROCEDURE LISTAR_ROLES
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre FROM rol;
END
GO

CREATE PROCEDURE OBTENER_ROL_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT id AS Id, nombre AS Nombre FROM rol WHERE id = @Id;
END
GO

CREATE PROCEDURE EXISTE_ROL_NOMBRE
    @Nombre VARCHAR(20),
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM rol WHERE nombre = @Nombre)
        SET @Existe = 1;
    ELSE
        SET @Existe = 0;
END
GO

CREATE PROCEDURE INSERTA_ROL
    @Nombre VARCHAR(20),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO rol (nombre)
    VALUES (@Nombre);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_ROL
    @Id BIGINT,
    @Nombre VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE rol
    SET nombre = @Nombre
    WHERE id = @Id;
END
GO

--==============USUARIO==================
CREATE PROCEDURE LISTAR_USUARIOS
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        u.id AS Id, u.nombre AS Nombre, u.correo AS Correo,
        u.password AS Password, u.rol_id AS RolId, u.activo AS Activo,
        r.nombre AS RolNombre
    FROM usuario u
    INNER JOIN rol r ON u.rol_id = r.id;
END
GO

CREATE PROCEDURE OBTENER_USUARIO_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        u.id AS Id, u.nombre AS Nombre, u.correo AS Correo,
        u.password AS Password, u.rol_id AS RolId, u.activo AS Activo,
        r.nombre AS RolNombre
    FROM usuario u
    INNER JOIN rol r ON u.rol_id = r.id
    WHERE u.id = @Id;
END
GO

CREATE PROCEDURE OBTENER_USUARIO_POR_CORREO
    @Correo VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        u.id AS Id, u.nombre AS Nombre, u.correo AS Correo,
        u.password AS Password, u.rol_id AS RolId, u.activo AS Activo,
        r.nombre AS RolNombre
    FROM usuario u
    INNER JOIN rol r ON u.rol_id = r.id
    WHERE u.correo = @Correo;
END
GO

CREATE PROCEDURE EXISTE_USUARIO_CORREO
    @Correo VARCHAR(150),
    @Existe BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM usuario WHERE correo = @Correo)
        SET @Existe = 1;
    ELSE
        SET @Existe = 0;
END
GO

CREATE PROCEDURE INSERTA_USUARIO
    @Nombre VARCHAR(100),
    @Correo VARCHAR(150),
    @Password VARCHAR(255),
    @RolId BIGINT,
    @Activo BIT,
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO usuario (nombre, correo, password, rol_id, activo)
    VALUES (@Nombre, @Correo, @Password, @RolId, @Activo);

    SET @Id = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE ACTUALIZA_USUARIO
    @Id BIGINT,
    @Nombre VARCHAR(100),
    @Correo VARCHAR(150),
    @Password VARCHAR(255),
    @RolId BIGINT,
    @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE usuario
    SET nombre = @Nombre,
        correo = @Correo,
        password = CASE WHEN @Password IS NULL OR @Password = '' THEN password ELSE @Password END,
        rol_id = @RolId,
        activo = @Activo
    WHERE id = @Id;
END
GO

--==============VENTA==================
CREATE PROCEDURE OBTENER_VENTA_POR_ID
    @Id BIGINT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        v.id AS Id, v.pedido_id AS PedidoId, v.cliente_id AS ClienteId,
        v.vendedor_id AS VendedorId, v.tipo AS Tipo, v.fecha AS Fecha, v.total AS Total,
        vend.nombre AS VendedorNombre, vend.correo AS VendedorCorreo,
        cli.nombre AS ClienteNombre, cli.correo AS ClienteCorreo
    FROM venta v
    INNER JOIN usuario vend ON v.vendedor_id = vend.id
    LEFT JOIN usuario cli ON v.cliente_id = cli.id
    WHERE v.id = @Id;
END
GO

CREATE PROCEDURE LISTAR_VENTAS_POR_FECHA
    @Desde DATETIME,
    @Hasta DATETIME
AS
BEGIN
    SET NOCOUNT ON;
    SELECT 
        v.id AS Id, v.pedido_id AS PedidoId, v.cliente_id AS ClienteId,
        v.vendedor_id AS VendedorId, v.tipo AS Tipo, v.fecha AS Fecha, v.total AS Total,
        vend.nombre AS VendedorNombre, vend.correo AS VendedorCorreo,
        cli.nombre AS ClienteNombre, cli.correo AS ClienteCorreo
    FROM venta v
    INNER JOIN usuario vend ON v.vendedor_id = vend.id
    LEFT JOIN usuario cli ON v.cliente_id = cli.id
    WHERE v.fecha BETWEEN @Desde AND @Hasta
    ORDER BY v.id DESC;
END
GO

CREATE PROCEDURE INSERTA_VENTA
    @PedidoId BIGINT = NULL,
    @ClienteId BIGINT = NULL,
    @VendedorId BIGINT,
    @Tipo VARCHAR(20),
    @Fecha DATETIME,
    @Total DECIMAL(10, 2),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO venta (pedido_id, cliente_id, vendedor_id, tipo, fecha, total)
    VALUES (@PedidoId, @ClienteId, @VendedorId, @Tipo, @Fecha, @Total);

    SET @Id = SCOPE_IDENTITY();
END
GO

--==============CHAT==================
CREATE PROCEDURE INSERTA_MENSAJE_CHAT
    @UsuarioId BIGINT,
    @UsuarioNombre VARCHAR(100),
    @Mensaje VARCHAR(500),
    @Id BIGINT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO mensaje_chat (usuario_id, usuario_nombre, mensaje, fecha_envio)
    VALUES (@UsuarioId, @UsuarioNombre, @Mensaje, GETDATE());

    SET @Id = SCOPE_IDENTITY();
END;
GO

CREATE PROCEDURE LISTAR_MENSAJES_CHAT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM (
        SELECT TOP 50
            id AS Id,
            usuario_id AS UsuarioId,
            usuario_nombre AS UsuarioNombre,
            mensaje AS Mensaje,
            fecha_envio AS FechaEnvio
        FROM mensaje_chat
        ORDER BY id DESC
    ) AS Ultimos
    ORDER BY Id ASC;
END;
GO