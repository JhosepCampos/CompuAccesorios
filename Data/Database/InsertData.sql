USE CompuAccesoriosBD;
GO

INSERT INTO rol (nombre) VALUES
('ADMINISTRADOR'),
('VENDEDOR'),
('CLIENTE');
GO

INSERT INTO usuario (nombre, correo, password, rol_id, activo) VALUES
('Administrador', 'administrador@compuaccesorios.com', '123456', 1, 1),
('Vendedor', 'vendedor@compuaccesorios.com', '123456', 2, 1),
('Cliente', 'cliente@compuaccesorios.com', '123456', 3, 1);
GO

INSERT INTO categoria (nombre, activo) VALUES
('Teclados y Ratones', 1),
('Audio y Streaming', 1),
('Monitores y Soportes', 1),
('Almacenamiento y Memorias', 1),
('Sillas Gamer y Ergonomía', 1),
('Redes y Conectividad', 1);
GO

INSERT INTO marca (nombre, activo) VALUES
('Logitech', 1),
('Razer', 1),
('HyperX', 1),
('Kingston', 1),
('ASUS', 1),
('Redragon', 1),
('TP-Link', 1);
GO

INSERT INTO producto (sku, nombre, descripcion, categoria_id, marca_id, precio, stock_minimo, activo, imagen) VALUES
('CA-001', 'Teclado Mecánico Logitech G Pro', 'Teclado mecánico compacto TKL con switches GX Blue táctiles, cable desmontable e iluminación RGB LIGHTSYNC.', 1, 1, 389.00, 3, 1, '/images/productos/497ef185-a9cd-4c4b-bc35-8ce2386c8920.jpg'),
('CA-002', 'Mouse Gamer Logitech G502 Hero', 'Mouse ergonómico con sensor HERO 25K, 11 botones programables y sistema de pesas ajustables.', 1, 1, 199.00, 5, 1, '/images/productos/6e228631-97e6-46af-9bd9-9306274d9049.webp'),
('CA-003', 'Audífonos HyperX Cloud II', 'Audífonos gamer con sonido envolvente virtual 7.1, almohadillas de espuma viscoelástica y micrófono con cancelación de ruido.', 2, 3, 329.00, 4, 1, '/images/productos/c10b3d47-87d8-4b7b-955d-f1d6d1ddb57a.webp'),
('CA-004', 'Micrófono HyperX QuadCast S', 'Micrófono condensador USB con iluminación RGB dinámica, soporte antivibración y cuatro patrones polares.', 2, 3, 549.00, 2, 1, '/images/productos/791162d6-aa01-4cfb-94de-92cee95d3f7c.webp'),
('CA-005', 'Monitor Gamer ASUS TUF 24" 165Hz', 'Monitor Full HD IPS de 24 pulgadas, tiempo de respuesta 1ms MPRT, FreeSync Premium y ajuste de inclinación.', 3, 5, 789.00, 3, 1, '/images/productos/14f97400-f383-4d98-a82f-dbb15c803619.webp'),
('CA-006', 'SSD NVMe Kingston NV2 1TB', 'Unidad de estado sólido M.2 2280 PCIe 4.0 NVMe con velocidades de lectura hasta 3500 MB/s.', 4, 4, 249.00, 5, 1, '/images/productos/e803cb1d-c41a-49f2-948a-0be6b363f02a.webp'),
('CA-007', 'Memoria RAM Kingston Fury Beast 16GB', 'Módulo DDR4 3200MHz CL16 con disipador de calor de bajo perfil para gaming y productividad.', 4, 4, 175.00, 6, 1, '/images/productos/0ecb8795-39d8-4fdd-b867-d4c3ae2aad5e.webp'),
('CA-008', 'Teclado Inalámbrico Redragon Kumara K552', 'Teclado mecánico 80% retroiluminado con switches Outemu Red y estructura reforzada en acero.', 1, 6, 165.00, 4, 1, '/images/productos/6b6fb9b3-b734-4d41-8262-a56b25b9bbb9.webp'),
('CA-009', 'Mousepad Razer Gigantus V2 Large', 'Alfombrilla de tela microtejida texturizada de alta densidad con base de goma antideslizante.', 1, 2, 89.00, 5, 1, '/images/productos/d2466915-4197-4a6b-8f0b-96bf05a5460d.jpg'),
('CA-010', 'Router Wi-Fi 6 TP-Link Archer AX55', 'Router Gigabit Dual Band AX3000 con 4 antenas de alta ganancia, OFDMA y seguridad HomeShield.', 6, 7, 310.00, 3, 1, '/images/productos/8399e151-0aff-4f23-80f4-52675e7716cf.webp'),
('CA-011', 'Silla Gamer Ergonomic Pro Negro/Azul', 'Silla ergonómica reclinable 155° con cojines lumbar y cervical, reposabrazos 3D y pistón clase 4.', 5, 6, 650.00, 2, 1, '/images/productos/0e55e2f1-1640-4b05-9d98-35f47e3520e2.webp'),
('CA-012', 'Webcam Logitech C920s Pro HD', 'Cámara web Full HD 1080p a 30fps con enfoque automático HD, corrección de luz y tapa de privacidad.', 2, 1, 285.00, 3, 0, '/images/productos/e8439be6-4b12-4ed4-8bfe-ee4fbc5b9317.webp');
GO

INSERT INTO inventario (producto_id, stock_fisico, reservado) VALUES
(1, 20, 0),
(2, 20, 0),
(3, 20, 0),
(4, 20, 0),
(5, 20, 0),
(6, 20, 0),
(7, 20, 0),
(8, 20, 0),
(9, 20, 0),
(10, 20, 0),
(11, 20, 0),
(12, 20, 0);
GO