-- Script de Inicialización de Datos Maestros
-- Sistema de Gestión Antonio Novoa e Hijo
-- Versión: 2.0
-- Fecha: Enero 2025

-- =====================================================
-- ESTADOS DE FACTURA
-- =====================================================
INSERT INTO EstadosFactura (nombre, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('PENDIENTE', GETDATE(), GETDATE(), 'SISTEMA', 0),
('APROBADO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('RECHAZADO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('CANCELADO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('ERROR', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- TIPOS DE COMPROBANTES
-- =====================================================
INSERT INTO TiposFactura (nombre, prefijo, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
-- Facturas Electrónicas
('Factura A', 'FACTURA_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Factura B', 'FACTURA_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Factura C', 'FACTURA_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Factura M', 'FACTURA_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Factura E', 'FACTURA_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Notas de Crédito
('Nota de Crédito A', 'NOTA_DE_CREDITO_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito B', 'NOTA_DE_CREDITO_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito C', 'NOTA_DE_CREDITO_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito M', 'NOTA_DE_CREDITO_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito E', 'NOTA_DE_CREDITO_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Notas de Débito
('Nota de Débito A', 'NOTA_DE_DEBITO_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito B', 'NOTA_DE_DEBITO_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito C', 'NOTA_DE_DEBITO_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito M', 'NOTA_DE_DEBITO_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito E', 'NOTA_DE_DEBITO_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Tickets
('Ticket A', 'TICKET_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket B', 'TICKET_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket C', 'TICKET_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket M', 'TICKET_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket E', 'TICKET_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Tickets Notas de Crédito
('Ticket Nota de Crédito A', 'TICKET_NOTA_DE_CREDITO_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Crédito B', 'TICKET_NOTA_DE_CREDITO_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Crédito C', 'TICKET_NOTA_DE_CREDITO_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Crédito M', 'TICKET_NOTA_DE_CREDITO_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Crédito E', 'TICKET_NOTA_DE_CREDITO_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Tickets Notas de Débito
('Ticket Nota de Débito A', 'TICKET_NOTA_DE_DEBITO_A', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Débito B', 'TICKET_NOTA_DE_DEBITO_B', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Débito C', 'TICKET_NOTA_DE_DEBITO_C', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Débito M', 'TICKET_NOTA_DE_DEBITO_M', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Ticket Nota de Débito E', 'TICKET_NOTA_DE_DEBITO_E', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Comprobantes Especiales
('Recibo', 'RECIBO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Presupuesto', 'PRESUPUESTO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Remito', 'REMITO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Orden de Compra', 'ORDEN_DE_COMPRA', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Comprobantes de Exportación
('Factura de Exportación', 'FACTURA_EXPORTACION', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito de Exportación', 'NOTA_DE_CREDITO_EXPORTACION', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito de Exportación', 'NOTA_DE_DEBITO_EXPORTACION', GETDATE(), GETDATE(), 'SISTEMA', 0),

-- Comprobantes de Turismo
('Factura de Turismo', 'FACTURA_TURISMO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Crédito de Turismo', 'NOTA_DE_CREDITO_TURISMO', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Nota de Débito de Turismo', 'NOTA_DE_DEBITO_TURISMO', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- ALICUOTAS DE IVA
-- =====================================================
INSERT INTO AlicuotaIva (nombre, porcentaje, descripcion, activo, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('IVA 21%', 21.00, 'Alícuota general de IVA', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('IVA 10.5%', 10.50, 'Alícuota reducida de IVA', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('IVA 27%', 27.00, 'Alícuota aumentada de IVA', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('IVA 0%', 0.00, 'Exento de IVA', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('IVA 2.5%', 2.50, 'Alícuota mínima de IVA', 1, GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- UNIDADES DE MEDIDA
-- =====================================================
INSERT INTO UnidadMedida (nombre, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('Unidad', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Kilogramo', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Gramo', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Litro', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Metro', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Metro Cuadrado', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Metro Cúbico', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Par', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Docena', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Caja', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Paquete', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Rollo', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- MEDIOS DE PAGO
-- =====================================================
INSERT INTO MediosPagos (nombre, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('Efectivo', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Tarjeta de Débito', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Tarjeta de Crédito', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Transferencia Bancaria', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Cheque', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Depósito Bancario', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Mercado Pago', GETDATE(), GETDATE(), 'SISTEMA', 0),
('PayPal', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Cuenta Corriente', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- CATEGORÍAS DE PRODUCTOS
-- =====================================================
INSERT INTO Categoria (nombre, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('Muebles de Living', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Muebles de Dormitorio', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Muebles de Cocina', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Muebles de Oficina', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Muebles de Jardín', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Colchones', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Almohadas', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Sábanas', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Cortinas', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Alfombras', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Iluminación', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Decoración', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- PERFILES DE USUARIO - Antonio Novoa e Hijo
-- =====================================================
INSERT INTO Perfiles (nombre, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('ADMINISTRADOR', GETDATE(), GETDATE(), 'SISTEMA', 0),
('VENDEDOR PINO (Sucursal 1)', GETDATE(), GETDATE(), 'SISTEMA', 0),
('VENDEDOR MELAMINA (Sucursal 2)', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Cajero', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Almacén', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Contador', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- SUCURSALES - Antonio Novoa e Hijo
-- =====================================================
INSERT INTO Sucursales (nombre, direccion, telefono, email, activa, tipoProducto, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('Sucursal Central', 'Calle 12 #1406 entre 61 y 62 - La Plata', '0221-1234-5678', 'central@antonionovoa.com', 1, 'General', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Sucursal Pino', 'Calle 12 #1406 entre 61 y 62 - La Plata', '0221-1234-5678', 'pino@antonionovoa.com', 1, 'Pino', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Sucursal Melamina', 'Calle 12 #1406 entre 61 y 62 - La Plata', '0221-1234-5678', 'melamina@antonionovoa.com', 1, 'Melamina', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- USUARIOS INICIALES - Antonio Novoa e Hijo
-- =====================================================
INSERT INTO Usuarios (correo, password, apellidoYnombre, telefono, idPerfil, sucursal, activo, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('admin@antonionovoa.com', 'Admin123!', 'Administrador Sistema', '0221-1111-1111', 1, 'Sucursal Central', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('vendedorpino@antonionovoa.com', 'Vendedor123!', 'Vendedor Pino', '0221-2222-2222', 2, 'Sucursal Pino', 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('vendedormelamina@antonionovoa.com', 'Vendedor123!', 'Vendedor Melamina', '0221-3333-3333', 3, 'Sucursal Melamina', 1, GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- CLIENTES DE PRUEBA
-- =====================================================
INSERT INTO Clientes (apellidoYnombre, email, telefono, direccion, localidad, provincia, codigoPostal, cuit, tipoDocumento, numeroDocumento, condicionIva, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('Consumidor Final', 'consumidor@email.com', '011-3333-3333', 'Calle Test 123', 'Buenos Aires', 'Buenos Aires', '1001', '20-00000000-0', 'CUIT', '20000000000', 'Consumidor Final', GETDATE(), GETDATE(), 'SISTEMA', 0),
('Empresa Test S.A.', 'empresa@test.com', '011-4444-4444', 'Av. Empresa 456', 'Buenos Aires', 'Buenos Aires', '1002', '30-12345678-9', 'CUIT', '30123456789', 'Responsable Inscripto', GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- PRODUCTOS DE PRUEBA - Antonio Novoa e Hijo
-- =====================================================
INSERT INTO Productos (codigo, nombre, descripcion, precio, stock, stockMinimo, idCategoria, idUnidadMedida, fechaCreacion, fechaLog, userLog, IsDeleted) VALUES 
('PIN001', 'Mesa de Pino 4 Personas', 'Mesa de comedor de pino natural', 120000.00, 8, 2, 1, 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('PIN002', 'Silla de Pino', 'Silla de comedor de pino', 25000.00, 20, 5, 1, 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('MEL001', 'Mesa de Melamina 6 Personas', 'Mesa de comedor de melamina', 180000.00, 6, 2, 1, 1, GETDATE(), GETDATE(), 'SISTEMA', 0),
('MEL002', 'Silla de Melamina', 'Silla de comedor de melamina', 35000.00, 15, 4, 1, 1, GETDATE(), GETDATE(), 'SISTEMA', 0);

-- =====================================================
-- MENSAJE DE CONFIRMACIÓN
-- =====================================================
PRINT 'Script de inicialización completado exitosamente.'
PRINT 'Sistema: Antonio Novoa e Hijo - Mueblería'
PRINT 'Ubicación: Calle 12 #1406 entre 61 y 62 - La Plata'
PRINT ''
PRINT 'Datos maestros insertados:'
PRINT '- Estados de Factura: 5 registros'
PRINT '- Tipos de Comprobantes: 33 registros'
PRINT '- Alicuotas de IVA: 5 registros'
PRINT '- Unidades de Medida: 12 registros'
PRINT '- Medios de Pago: 9 registros'
PRINT '- Categorías: 12 registros'
PRINT '- Perfiles: 6 registros'
PRINT '- Sucursales: 3 registros (Central, Pino, Melamina)'
PRINT '- Usuarios: 3 registros'
PRINT '- Clientes: 2 registros'
PRINT '- Productos: 4 registros (Pino y Melamina)'
PRINT ''
PRINT 'El sistema está listo para funcionar.'
PRINT 'Credenciales de acceso:'
PRINT 'Administrador: admin@antonionovoa.com / Admin123!'
PRINT 'Vendedor Pino: vendedorpino@antonionovoa.com / Vendedor123!'
PRINT 'Vendedor Melamina: vendedormelamina@antonionovoa.com / Vendedor123!'
PRINT ''
PRINT 'Integración TuFacturaApp: Configurada y lista'
PRINT 'Soporte: PCFix LP - pcfixlp@gmail.com'
