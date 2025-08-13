# Resumen de Endpoints - Sistema Antonio Novoa e Hijo

## Información General

- **Base URL**: `https://api.antonionovoa.com/`
- **Versión API**: 2.0
- **Formato**: JSON
- **Autenticación**: Bearer Token (futuro)
- **CORS**: Habilitado para todos los orígenes

---

## Estructura de Respuestas

### Respuesta Exitosa
```json
{
  "status": "success",
  "data": { ... },
  "message": "Operación completada exitosamente"
}
```

### Respuesta de Error
```json
{
  "status": "error",
  "message": "Descripción del error",
  "code": "ERROR_CODE"
}
```

---

## Endpoints por Módulo

### 📦 Productos

#### Obtener Producto por ID
- **URL**: `GET /productos/obtener/{id}`
- **Descripción**: Obtiene un producto específico por su ID
- **Parámetros**: `id` (int) - ID del producto
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "codigo": "PIN001",
  "nombre": "Mesa de Pino 4 Personas",
  "descripcion": "Mesa de comedor de pino natural",
  "precio": 120000.00,
  "stock": 8,
  "stockMinimo": 2,
  "idCategoria": 1,
  "idUnidadMedida": 1,
  "fechaCreacion": "2025-01-13T10:00:00",
  "userLog": "admin",
  "fechaLog": "2025-01-13T10:00:00"
}
```

#### Listar Productos
- **URL**: `GET /productos/listar`
- **Descripción**: Obtiene lista de todos los productos activos
- **Respuesta Exitosa**: 200 OK
```json
[
  {
    "id": 1,
    "codigo": "PIN001",
    "nombre": "Mesa de Pino 4 Personas",
    "precio": 120000.00,
    "stock": 8,
    "stockMinimo": 2
  }
]
```

#### Crear Producto
- **URL**: `POST /productos/crear`
- **Descripción**: Crea un nuevo producto
- **Request Body**:
```json
{
  "codigo": "PIN003",
  "nombre": "Silla de Pino",
  "descripcion": "Silla de comedor de pino",
  "precio": 25000.00,
  "stock": 20,
  "stockMinimo": 5,
  "idCategoria": 1,
  "idUnidadMedida": 1
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Producto
- **URL**: `PUT /productos/actualizar`
- **Descripción**: Actualiza un producto existente
- **Request Body**:
```json
{
  "id": 1,
  "codigo": "PIN001",
  "nombre": "Mesa de Pino 4 Personas Actualizada",
  "precio": 125000.00,
  "stock": 10,
  "stockMinimo": 3
}
```
- **Respuesta Exitosa**: 200 OK

#### Eliminar Producto
- **URL**: `DELETE /productos/eliminar/{id}`
- **Descripción**: Elimina (soft delete) un producto
- **Parámetros**: `id` (int) - ID del producto
- **Respuesta Exitosa**: 200 OK

---

### 🛒 Ventas

#### Obtener Venta por ID
- **URL**: `GET /ventas/obtener/{id}`
- **Descripción**: Obtiene una venta específica por su ID
- **Parámetros**: `id` (int) - ID de la venta
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "idCliente": 1,
  "idMedioPago": 1,
  "fecha": "2025-01-13T10:00:00",
  "total": 145000.00,
  "detalles": [
    {
      "id": 1,
      "idProducto": 1,
      "cantidad": 1,
      "precioUnitario": 120000.00,
      "subtotal": 120000.00
    }
  ]
}
```

#### Listar Ventas
- **URL**: `GET /ventas/listar`
- **Descripción**: Obtiene lista de todas las ventas
- **Respuesta Exitosa**: 200 OK

#### Crear Venta
- **URL**: `POST /ventas/crear`
- **Descripción**: Crea una nueva venta
- **Request Body**:
```json
{
  "idCliente": 1,
  "idMedioPago": 1,
  "detalles": [
    {
      "idProducto": 1,
      "cantidad": 1,
      "precioUnitario": 120000.00
    }
  ]
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Venta
- **URL**: `PUT /ventas/actualizar`
- **Descripción**: Actualiza una venta existente
- **Respuesta Exitosa**: 200 OK

---

### 🧾 Facturas

#### Obtener Factura por ID
- **URL**: `GET /facturas/obtener/{id}`
- **Descripción**: Obtiene una factura específica por su ID
- **Parámetros**: `id` (int) - ID de la factura
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "idEstado": 2,
  "idTipoComprobante": 1,
  "idCliente": 1,
  "fecha": "2025-01-13T10:00:00",
  "total": 145200.00,
  "CAE": "12345678901234",
  "PDF": "https://api.tufacturaapp.com/pdf/123456",
  "TuFacturaAppId": "tf_123456",
  "EstadoTuFacturaApp": "APROBADO",
  "SincronizadoTuFacturaApp": true
}
```

#### Generar Factura
- **URL**: `POST /facturas/generar`
- **Descripción**: Genera una nueva factura con integración TuFacturaApp
- **Request Body**:
```json
{
  "idTipoComprobante": 1,
  "idCliente": 1,
  "detalles": [
    {
      "idProducto": 1,
      "cantidad": 1,
      "precioUnitario": 120000.00,
      "idAlicuotaIva": 1
    }
  ]
}
```
- **Respuesta Exitosa**: 200 OK
```json
{
  "cae": "12345678901234",
  "pdf": "https://api.tufacturaapp.com/pdf/123456",
  "estado": "APROBADO",
  "mensaje": "Factura generada exitosamente"
}
```

#### Cancelar Factura
- **URL**: `POST /facturas/cancelar`
- **Descripción**: Cancela una factura con integración TuFacturaApp
- **Request Body**:
```json
{
  "id": 1,
  "motivo": "Error en datos del cliente"
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Estado
- **URL**: `POST /facturas/actualizar-estado`
- **Descripción**: Actualiza el estado de una factura
- **Request Body**:
```json
{
  "id": 1,
  "isdelete": false,
  "log": "Actualización manual"
}
```
- **Respuesta Exitosa**: 200 OK

#### Sincronizar Estado
- **URL**: `POST /facturas/sincronizar-estado/{id}`
- **Descripción**: Sincroniza el estado con TuFacturaApp
- **Parámetros**: `id` (int) - ID de la factura
- **Respuesta Exitosa**: 200 OK

#### Estado TuFacturaApp
- **URL**: `GET /facturas/estado-tufacturaapp/{id}`
- **Descripción**: Obtiene el estado de una factura en TuFacturaApp
- **Parámetros**: `id` (int) - ID de la factura
- **Respuesta Exitosa**: 200 OK

---

### 👥 Clientes

#### Obtener Cliente por ID
- **URL**: `GET /clientes/obtener/{id}`
- **Descripción**: Obtiene un cliente específico por su ID
- **Parámetros**: `id` (int) - ID del cliente
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "apellidoYnombre": "Consumidor Final",
  "email": "consumidor@email.com",
  "telefono": "011-3333-3333",
  "direccion": "Calle Test 123",
  "localidad": "Buenos Aires",
  "provincia": "Buenos Aires",
  "codigoPostal": "1001",
  "cuit": "20-00000000-0",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20000000000",
  "condicionIva": "Consumidor Final"
}
```

#### Listar Clientes
- **URL**: `GET /clientes/listar`
- **Descripción**: Obtiene lista de todos los clientes
- **Respuesta Exitosa**: 200 OK

#### Crear Cliente
- **URL**: `POST /clientes/crear`
- **Descripción**: Crea un nuevo cliente
- **Request Body**:
```json
{
  "apellidoYnombre": "Nuevo Cliente",
  "email": "nuevo@cliente.com",
  "telefono": "011-5555-5555",
  "direccion": "Av. Nueva 123",
  "localidad": "Buenos Aires",
  "provincia": "Buenos Aires",
  "codigoPostal": "1003",
  "cuit": "20-12345678-9",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20123456789",
  "condicionIva": "Responsable Inscripto"
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Cliente
- **URL**: `PUT /clientes/actualizar`
- **Descripción**: Actualiza un cliente existente
- **Respuesta Exitosa**: 200 OK

---

### 👤 Usuarios

#### Obtener Usuario por ID
- **URL**: `GET /usuarios/obtener/{id}`
- **Descripción**: Obtiene un usuario específico por su ID
- **Parámetros**: `id` (int) - ID del usuario
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "correo": "admin@antonionovoa.com",
  "apellidoYnombre": "Administrador Sistema",
  "telefono": "0221-1111-1111",
  "idPerfil": 1,
  "sucursal": "Sucursal Central",
  "activo": true
}
```

#### Listar Usuarios
- **URL**: `GET /usuarios/listar`
- **Descripción**: Obtiene lista de todos los usuarios
- **Respuesta Exitosa**: 200 OK

#### Crear Usuario
- **URL**: `POST /usuarios/crear`
- **Descripción**: Crea un nuevo usuario
- **Request Body**:
```json
{
  "correo": "nuevo@usuario.com",
  "password": "Password123!",
  "apellidoYnombre": "Nuevo Usuario",
  "telefono": "0221-6666-6666",
  "idPerfil": 2,
  "sucursal": "Sucursal Pino",
  "activo": true
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Usuario
- **URL**: `PUT /usuarios/actualizar`
- **Descripción**: Actualiza un usuario existente
- **Respuesta Exitosa**: 200 OK

---

### 🏢 Sucursales

#### Obtener Sucursal por ID
- **URL**: `GET /sucursales/obtener/{id}`
- **Descripción**: Obtiene una sucursal específica por su ID
- **Parámetros**: `id` (int) - ID de la sucursal
- **Respuesta Exitosa**: 200 OK
```json
{
  "id": 1,
  "nombre": "Sucursal Central",
  "direccion": "Calle 12 #1406 entre 61 y 62 - La Plata",
  "telefono": "0221-1234-5678",
  "email": "central@antonionovoa.com",
  "activa": true,
  "tipoProducto": "General"
}
```

#### Listar Sucursales
- **URL**: `GET /sucursales/listar`
- **Descripción**: Obtiene lista de todas las sucursales
- **Respuesta Exitosa**: 200 OK

#### Crear Sucursal
- **URL**: `POST /sucursales/crear`
- **Descripción**: Crea una nueva sucursal
- **Request Body**:
```json
{
  "nombre": "Nueva Sucursal",
  "direccion": "Av. Nueva 456",
  "telefono": "0221-7777-7777",
  "email": "nueva@antonionovoa.com",
  "activa": true,
  "tipoProducto": "General"
}
```
- **Respuesta Exitosa**: 200 OK

#### Actualizar Sucursal
- **URL**: `PUT /sucursales/actualizar`
- **Descripción**: Actualiza una sucursal existente
- **Respuesta Exitosa**: 200 OK

---

### 📊 Datos Maestros

#### Tipos de Facturas
- **URL**: `GET /tiposfacturas/listar`
- **Descripción**: Obtiene lista de tipos de comprobantes
- **Respuesta Exitosa**: 200 OK
```json
[
  {
    "id": 1,
    "nombre": "Factura A",
    "prefijo": "FACTURA_A"
  }
]
```

#### Estados de Factura
- **URL**: `GET /estadosfactura/listar`
- **Descripción**: Obtiene lista de estados de factura
- **Respuesta Exitosa**: 200 OK
```json
[
  {
    "id": 1,
    "nombre": "PENDIENTE"
  }
]
```

#### Alicuotas de IVA
- **URL**: `GET /alicuotaiva/listar`
- **Descripción**: Obtiene lista de alícuotas de IVA
- **Respuesta Exitosa**: 200 OK
```json
[
  {
    "id": 1,
    "nombre": "IVA 21%",
    "porcentaje": 21.00,
    "descripcion": "Alícuota general de IVA",
    "activo": true
  }
]
```

#### Unidades de Medida
- **URL**: `GET /unidadmedida/listar`
- **Descripción**: Obtiene lista de unidades de medida
- **Respuesta Exitosa**: 200 OK

#### Medios de Pago
- **URL**: `GET /mediospago/listar`
- **Descripción**: Obtiene lista de medios de pago
- **Respuesta Exitosa**: 200 OK

#### Categorías
- **URL**: `GET /categoria/listar`
- **Descripción**: Obtiene lista de categorías de productos
- **Respuesta Exitosa**: 200 OK

#### Perfiles
- **URL**: `GET /perfiles/listar`
- **Descripción**: Obtiene lista de perfiles de usuario
- **Respuesta Exitosa**: 200 OK

---

### 📈 Stock

#### Movimientos de Stock
- **URL**: `GET /stock/movimientos/{idProducto}`
- **Descripción**: Obtiene movimientos de stock de un producto
- **Parámetros**: `idProducto` (int) - ID del producto
- **Respuesta Exitosa**: 200 OK

#### Alertas de Stock
- **URL**: `GET /stock/alertas`
- **Descripción**: Obtiene productos con stock bajo
- **Respuesta Exitosa**: 200 OK

---

### 📝 Eventos Log

#### Listar Eventos
- **URL**: `GET /eventoslog/listar`
- **Descripción**: Obtiene lista de eventos del sistema
- **Respuesta Exitosa**: 200 OK
```json
[
  {
    "id": 1,
    "usuario": "admin",
    "accion": "CREAR_PRODUCTO",
    "descripcion": "Producto PIN001 creado",
    "fecha": "2025-01-13T10:00:00",
    "ip": "192.168.1.1"
  }
]
```

---

## Códigos de Estado HTTP

- **200 OK**: Operación exitosa
- **201 Created**: Recurso creado exitosamente
- **400 Bad Request**: Datos de entrada inválidos
- **401 Unauthorized**: No autorizado
- **404 Not Found**: Recurso no encontrado
- **500 Internal Server Error**: Error interno del servidor

---

## Autenticación (Futuro)

```http
Authorization: Bearer <token>
```

---

## Rate Limiting (Futuro)

- **Límite**: 1000 requests por hora por IP
- **Headers de respuesta**:
  - `X-RateLimit-Limit`
  - `X-RateLimit-Remaining`
  - `X-RateLimit-Reset`

---

## Versiones

- **v1.0**: Versión inicial
- **v2.0**: Versión actual con TuFacturaApp

---

*Documento generado el 13/01/2025*
*Versión API: 2.0*
*Sistema: Antonio Novoa e Hijo*
