CREATE DATABASE CompuAccesoriosBD;
GO

USE CompuAccesoriosBD;
GO

-- 1. Tabla ROL
CREATE TABLE rol (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(20) NOT NULL UNIQUE
);
GO

-- 2. Tabla USUARIO
CREATE TABLE usuario (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL,
    correo VARCHAR(150) NOT NULL UNIQUE,
    password VARCHAR(255) NOT NULL,
    rol_id BIGINT NOT NULL,
    activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_usuario_rol FOREIGN KEY (rol_id) REFERENCES rol(id)
);
GO

-- 3. Tabla CATEGORIA
CREATE TABLE categoria (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    activo BIT NOT NULL DEFAULT 1
);
GO

-- 4. Tabla MARCA
CREATE TABLE marca (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    activo BIT NOT NULL DEFAULT 1
);
GO

-- 5. Tabla PRODUCTO
CREATE TABLE producto (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    sku VARCHAR(20) NOT NULL UNIQUE,
    nombre VARCHAR(120) NOT NULL,
    descripcion VARCHAR(600) NOT NULL,
    categoria_id BIGINT NOT NULL,
    marca_id BIGINT NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    stock_minimo BIGINT NOT NULL DEFAULT 3,
    activo BIT NOT NULL DEFAULT 1,
    imagen VARCHAR(500) NOT NULL DEFAULT 'general',
    CONSTRAINT FK_producto_categoria FOREIGN KEY (categoria_id) REFERENCES categoria(id),
    CONSTRAINT FK_producto_marca FOREIGN KEY (marca_id) REFERENCES marca(id)
);
GO

-- 6. Tabla INVENTARIO (1 a 1 con Producto)
CREATE TABLE inventario (
    producto_id BIGINT PRIMARY KEY,
    stock_fisico BIGINT NOT NULL DEFAULT 0,
    reservado BIGINT NOT NULL DEFAULT 0,
    CONSTRAINT FK_inventario_producto FOREIGN KEY (producto_id) REFERENCES producto(id)
);
GO

-- 7. Tabla MOVIMIENTOS_INVENTARIO
CREATE TABLE movimientos_inventario (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    producto_id BIGINT NOT NULL,
    usuario_id BIGINT NULL,
    tipo VARCHAR(20) NOT NULL,
    cantidad BIGINT NOT NULL,
    motivo VARCHAR(200) NOT NULL,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_movimiento_producto FOREIGN KEY (producto_id) REFERENCES producto(id),
    CONSTRAINT FK_movimiento_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id)
);
GO

-- 8. Tabla PEDIDO
CREATE TABLE pedido (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    cliente_id BIGINT NOT NULL,
    token VARCHAR(64) NOT NULL,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    vence DATETIME NOT NULL,
    estado VARCHAR(25) NOT NULL,
    total DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_pedido_cliente FOREIGN KEY (cliente_id) REFERENCES usuario(id)
);
GO

-- 9. Tabla DETALLE_PEDIDO
CREATE TABLE detalle_pedido (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    pedido_id BIGINT NOT NULL,
    producto_id BIGINT NOT NULL,
    cantidad BIGINT NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_detalle_pedido FOREIGN KEY (pedido_id) REFERENCES pedido(id),
    CONSTRAINT FK_detalle_pedido_producto FOREIGN KEY (producto_id) REFERENCES producto(id)
);
GO

-- 10. Tabla VENTA
CREATE TABLE venta (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    pedido_id BIGINT NULL,
    cliente_id BIGINT NULL,
    vendedor_id BIGINT NOT NULL,
    tipo VARCHAR(20) NOT NULL,
    fecha DATETIME NOT NULL DEFAULT GETDATE(),
    total DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_venta_pedido FOREIGN KEY (pedido_id) REFERENCES pedido(id),
    CONSTRAINT FK_venta_cliente FOREIGN KEY (cliente_id) REFERENCES usuario(id),
    CONSTRAINT FK_venta_vendedor FOREIGN KEY (vendedor_id) REFERENCES usuario(id)
);
GO

-- 11. Tabla DETALLE_VENTA
CREATE TABLE detalle_venta (
    id BIGINT IDENTITY(1,1) PRIMARY KEY,
    venta_id BIGINT NOT NULL,
    producto_id BIGINT NOT NULL,
    cantidad BIGINT NOT NULL,
    precio DECIMAL(10, 2) NOT NULL,
    CONSTRAINT FK_detalle_venta FOREIGN KEY (venta_id) REFERENCES venta(id),
    CONSTRAINT FK_detalle_venta_producto FOREIGN KEY (producto_id) REFERENCES producto(id)
);
GO

-- Datos iniciales obligatorios (IDs: 1 = ADMINISTRADOR, 2 = VENDEDOR, 3 = CLIENTE)
INSERT INTO rol (nombre) VALUES ('ADMINISTRADOR'), ('VENDEDOR'), ('CLIENTE');
GO

-- Usuario Administrador inicial para que puedas probar Login como Admin de inmediato
INSERT INTO usuario (nombre, correo, password, rol_id, activo)
VALUES 
    ('Administrador', 'admin@compuaccesorios.com', '1234', 1, 1),
    ('Vendedor Prueba', 'vendedor@compuaccesorios.com', '1234', 2, 1),
    ('Cliente Prueba', 'cliente@compuaccesorios.com', '1234', 3, 1);
GO