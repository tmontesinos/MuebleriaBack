# ENDPOINTS DEL BACKEND - SISTEMA MUEBLERÍA

**Base URL:** `https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/`

---

## 📋 PRODUCTOS

### Obtener Todos los Productos
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los productos
- **Parámetros:** Ninguno
- **Respuesta:** Lista de productos

### Obtener Producto por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/obtener/{id}`
- **Descripción:** Obtiene un producto específico por su ID
- **Parámetros:** `{id}` - ID del producto
- **Respuesta:** Producto encontrado

### Obtener Producto por Código
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/obtener-por-codigo/{codigo}`
- **Descripción:** Obtiene un producto por su código
- **Parámetros:** `{codigo}` - Código del producto
- **Respuesta:** Producto encontrado

### Obtener Productos por Categoría
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/obtener-por-categoria/{idCategoria}`
- **Descripción:** Obtiene todos los productos de una categoría específica
- **Parámetros:** `{idCategoria}` - ID de la categoría
- **Respuesta:** Lista de productos de la categoría

### Obtener Productos con Stock Bajo
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/obtener-con-stock-bajo/{stockMinimo?}`
- **Descripción:** Obtiene productos con stock por debajo del mínimo
- **Parámetros:** `{stockMinimo}` - Stock mínimo (opcional, por defecto 10)
- **Respuesta:** Lista de productos con stock bajo

### Crear Nuevo Producto
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/nuevo`
- **Descripción:** Crea un nuevo producto
- **Parámetros:** Body con datos del producto
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "idCategoria": 1,
  "codigo": "PROD001",
  "nombre": "Sofá 3 Plazas",
  "precio": 150000.00,
  "stock": 10,
  "stockMinimo": 5,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Producto
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/editar`
- **Descripción:** Actualiza un producto existente
- **Parámetros:** Body con datos del producto
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "idCategoria": 1,
  "codigo": "PROD001",
  "nombre": "Sofá 3 Plazas Actualizado",
  "precio": 160000.00,
  "stock": 8,
  "stockMinimo": 5,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Actualizar Stock
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/actualizar-stock`
- **Descripción:** Actualiza el stock de un producto
- **Parámetros:** Body con `{id, nuevoStock, userLog}`
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "id": 1,
  "nuevoStock": 15,
  "userLog": "admin@antonionovoa.com"
}
```

### Actualizar Estado
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/productos/actualizar-estado`
- **Descripción:** Actualiza el estado de eliminación de un producto
- **Parámetros:** Body con `{id, isdelete, userLog}`
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "id": 1,
  "isdelete": true,
  "userLog": "admin@antonionovoa.com"
}
```

---

## 👥 CLIENTES

### Obtener Todos los Clientes
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/clientes/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los clientes
- **Parámetros:** Ninguno
- **Respuesta:** Lista de clientes

### Obtener Cliente por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/clientes/obtener/{id}`
- **Descripción:** Obtiene un cliente específico por su ID
- **Parámetros:** `{id}` - ID del cliente
- **Respuesta:** Cliente encontrado

### Crear Nuevo Cliente
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/clientes/nuevo`
- **Descripción:** Crea un nuevo cliente
- **Parámetros:** Body con datos del cliente
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "apellidoYnombre": "García, Juan Carlos",
  "email": "juan.garcia@email.com",
  "telefono": "0221-456-7890",
  "direccion": "Calle 50 #1234",
  "localidad": "La Plata",
  "provincia": "Buenos Aires",
  "codigoPostal": "1900",
  "cuit": "20-12345678-9",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20123456789",
  "condicionIva": "Responsable Inscripto",
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Cliente
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/clientes/editar`
- **Descripción:** Actualiza un cliente existente
- **Parámetros:** Body con datos del cliente
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "apellidoYnombre": "García, Juan Carlos",
  "email": "juan.garcia.nuevo@email.com",
  "telefono": "0221-456-7891",
  "direccion": "Calle 50 #1235",
  "localidad": "La Plata",
  "provincia": "Buenos Aires",
  "codigoPostal": "1900",
  "cuit": "20-12345678-9",
  "tipoDocumento": "CUIT",
  "numeroDocumento": "20123456789",
  "condicionIva": "Responsable Inscripto",
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 🛒 VENTAS

### Obtener Venta por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/ventas/obtener/{id}`
- **Descripción:** Obtiene una venta específica por su ID
- **Parámetros:** `{id}` - ID de la venta
- **Respuesta:** Venta encontrada

### Obtener Todas las Ventas
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/ventas/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las ventas
- **Parámetros:** Ninguno
- **Respuesta:** Lista de ventas

### Obtener Ventas por Sucursal
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/ventas/obtener-por-sucursal/{sucursal}`
- **Descripción:** Obtiene las ventas de una sucursal específica
- **Parámetros:** `{sucursal}` - Nombre de la sucursal (PINO o MELAMINA)
- **Respuesta:** Lista de ventas de la sucursal

### Crear Nueva Venta
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/ventas/nueva`
- **Descripción:** Crea una nueva venta
- **Parámetros:** Body con datos de la venta
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "idCliente": 1,
  "idUsuario": 1,
  "idMedioPago": 1,
  "fechaVenta": "2025-01-15T14:30:00",
  "totalVenta": 150000.00,
  "estadoVenta": "COMPLETADA",
  "sucursal": "PINO",
  "observaciones": "Venta con entrega a domicilio",
  "fechaCreacion": "2025-01-15T14:30:00",
  "userLog": "vendedorpino@antonionovoa.com"
}
```

### Editar Venta
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/ventas/editar`
- **Descripción:** Actualiza una venta existente
- **Parámetros:** Body con datos de la venta
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "idCliente": 1,
  "idUsuario": 1,
  "idMedioPago": 2,
  "fechaVenta": "2025-01-15T14:30:00",
  "totalVenta": 160000.00,
  "estadoVenta": "COMPLETADA",
  "sucursal": "PINO",
  "observaciones": "Venta actualizada con descuento",
  "fechaLog": "2025-01-15T15:30:00",
  "userLog": "vendedorpino@antonionovoa.com"
}
```

---

## 👤 USUARIOS

### Autenticar Usuario
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/usuarios/autenticar`
- **Descripción:** Autentica un usuario con credenciales
- **Parámetros:** Body con `{correo, clave}`
- **Respuesta:** Usuario autenticado

**Ejemplo de Body:**
```json
{
  "correo": "admin@antonionovoa.com",
  "clave": "Admin123!"
}
```

### Obtener Todos los Usuarios
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/usuarios/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los usuarios
- **Parámetros:** Ninguno
- **Respuesta:** Lista de usuarios

### Obtener Usuario por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/usuarios/obtener/{id}`
- **Descripción:** Obtiene un usuario específico por su ID
- **Parámetros:** `{id}` - ID del usuario
- **Respuesta:** Usuario encontrado

### Crear Nuevo Usuario
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/usuarios/nuevo`
- **Descripción:** Crea un nuevo usuario
- **Parámetros:** Body con datos del usuario
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "María González",
  "clave": "Maria123!",
  "correo": "maria.gonzalez@antonionovoa.com",
  "idPerfil": 2,
  "activo": true,
  "sucursal": "PINO",
  "ultimoAcceso": null,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Usuario
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/usuarios/editar`
- **Descripción:** Actualiza un usuario existente
- **Parámetros:** Body con datos del usuario
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "María González",
  "clave": "Maria123!",
  "correo": "maria.gonzalez.nuevo@antonionovoa.com",
  "idPerfil": 2,
  "activo": true,
  "sucursal": "PINO",
  "ultimoAcceso": "2025-01-15T10:30:00",
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 🏢 SUCURSALES

### Obtener Todas las Sucursales
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/sucursales/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las sucursales
- **Parámetros:** Ninguno
- **Respuesta:** Lista de sucursales

### Obtener Sucursal por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/sucursales/obtener/{id}`
- **Descripción:** Obtiene una sucursal específica por su ID
- **Parámetros:** `{id}` - ID de la sucursal
- **Respuesta:** Sucursal encontrada

### Crear Nueva Sucursal
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/sucursales/nueva`
- **Descripción:** Crea una nueva sucursal
- **Parámetros:** Body con datos de la sucursal
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "Sucursal Norte",
  "direccion": "Calle 7 #1500 entre 60 y 61 - La Plata",
  "telefono": "0221-987-6543",
  "email": "norte@antonionovoa.com",
  "tipoProducto": "General",
  "activa": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Sucursal
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/sucursales/editar`
- **Descripción:** Actualiza una sucursal existente
- **Parámetros:** Body con datos de la sucursal
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "Sucursal Norte",
  "direccion": "Calle 7 #1501 entre 60 y 61 - La Plata",
  "telefono": "0221-987-6544",
  "email": "norte.actualizado@antonionovoa.com",
  "tipoProducto": "General",
  "activa": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📊 STOCK

### Obtener Movimientos de Stock
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/stock/obtener-movimientos`
- **Descripción:** Obtiene todos los movimientos de stock
- **Parámetros:** Ninguno
- **Respuesta:** Lista de movimientos de stock

### Obtener Movimientos por Producto
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/stock/obtener-por-producto/{idProducto}`
- **Descripción:** Obtiene los movimientos de stock de un producto específico
- **Parámetros:** `{idProducto}` - ID del producto
- **Respuesta:** Lista de movimientos del producto

### Crear Movimiento de Stock
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/stock/nuevo-movimiento`
- **Descripción:** Crea un nuevo movimiento de stock
- **Parámetros:** Body con datos del movimiento
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "idProducto": 1,
  "idTipoMovimiento": 1,
  "Cantidad": 5,
  "Fecha": "2025-01-15T10:30:00",
  "motivo": "Entrada por compra",
  "idVenta": null,
  "idFactura": null,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 🧾 FACTURAS

### Obtener Todas las Facturas
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/facturas/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las facturas
- **Parámetros:** Ninguno
- **Respuesta:** Lista de facturas

### Obtener Factura por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/facturas/obtener/{id}`
- **Descripción:** Obtiene una factura específica por su ID
- **Parámetros:** `{id}` - ID de la factura
- **Respuesta:** Factura encontrada

### Crear Nueva Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/facturas/nueva`
- **Descripción:** Crea una nueva factura
- **Parámetros:** Body con datos de la factura
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "idCliente": 1,
  "idUsuario": 1,
  "idTipoFactura": 1,
  "idEstadoFactura": 1,
  "fechaFactura": "2025-01-15T14:30:00",
  "numeroFactura": "A-0001-00000001",
  "subtotal": 123966.94,
  "totalIva": 26033.06,
  "totalFactura": 150000.00,
  "observaciones": "Factura A con IVA discriminado",
  "fechaCreacion": "2025-01-15T14:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/facturas/editar`
- **Descripción:** Actualiza una factura existente
- **Parámetros:** Body con datos de la factura
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "idCliente": 1,
  "idUsuario": 1,
  "idTipoFactura": 1,
  "idEstadoFactura": 2,
  "fechaFactura": "2025-01-15T14:30:00",
  "numeroFactura": "A-0001-00000001",
  "subtotal": 123966.94,
  "totalIva": 26033.06,
  "totalFactura": 150000.00,
  "observaciones": "Factura A aprobada",
  "fechaLog": "2025-01-15T15:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📋 CATEGORÍAS

### Obtener Todas las Categorías
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/categorias/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las categorías
- **Parámetros:** Ninguno
- **Respuesta:** Lista de categorías

### Obtener Categoría por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/categorias/obtener/{id}`
- **Descripción:** Obtiene una categoría específica por su ID
- **Parámetros:** `{id}` - ID de la categoría
- **Respuesta:** Categoría encontrada

### Crear Nueva Categoría
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/categorias/nueva`
- **Descripción:** Crea una nueva categoría
- **Parámetros:** Body con datos de la categoría
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "Muebles de Jardín",
  "descripcion": "Muebles para exteriores y jardín",
  "activa": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Categoría
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/categorias/editar`
- **Descripción:** Actualiza una categoría existente
- **Parámetros:** Body con datos de la categoría
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "Muebles de Jardín y Exterior",
  "descripcion": "Muebles para exteriores, jardín y terraza",
  "activa": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📏 UNIDADES DE MEDIDA

### Obtener Todas las Unidades de Medida
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/unidadmedida/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las unidades de medida
- **Parámetros:** Ninguno
- **Respuesta:** Lista de unidades de medida

### Obtener Unidad de Medida por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/unidadmedida/obtener/{id}`
- **Descripción:** Obtiene una unidad de medida específica por su ID
- **Parámetros:** `{id}` - ID de la unidad de medida
- **Respuesta:** Unidad de medida encontrada

### Crear Nueva Unidad de Medida
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/unidadmedida/nueva`
- **Descripción:** Crea una nueva unidad de medida
- **Parámetros:** Body con datos de la unidad de medida
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "Metro Lineal",
  "abreviatura": "ml",
  "descripcion": "Metro lineal para cortes",
  "activa": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Unidad de Medida
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/unidadmedida/editar`
- **Descripción:** Actualiza una unidad de medida existente
- **Parámetros:** Body con datos de la unidad de medida
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "Metro Lineal",
  "abreviatura": "ml",
  "descripcion": "Metro lineal para cortes de madera",
  "activa": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 💳 MEDIOS DE PAGO

### Obtener Todos los Medios de Pago
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/mediospago/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los medios de pago
- **Parámetros:** Ninguno
- **Respuesta:** Lista de medios de pago

### Obtener Medio de Pago por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/mediospago/obtener/{id}`
- **Descripción:** Obtiene un medio de pago específico por su ID
- **Parámetros:** `{id}` - ID del medio de pago
- **Respuesta:** Medio de pago encontrado

### Crear Nuevo Medio de Pago
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/mediospago/nuevo`
- **Descripción:** Crea un nuevo medio de pago
- **Parámetros:** Body con datos del medio de pago
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "Mercado Pago",
  "descripcion": "Pago a través de Mercado Pago",
  "activo": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Medio de Pago
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/mediospago/editar`
- **Descripción:** Actualiza un medio de pago existente
- **Parámetros:** Body con datos del medio de pago
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "Mercado Pago",
  "descripcion": "Pago a través de Mercado Pago con QR",
  "activo": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 🏷️ ALICUOTAS DE IVA

### Obtener Todas las Alicuotas de IVA
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/alicuotaiva/obtener-todas`
- **Descripción:** Obtiene la lista completa de todas las alícuotas de IVA
- **Parámetros:** Ninguno
- **Respuesta:** Lista de alícuotas de IVA

### Obtener Alicuota de IVA por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/alicuotaiva/obtener/{id}`
- **Descripción:** Obtiene una alícuota de IVA específica por su ID
- **Parámetros:** `{id}` - ID de la alícuota de IVA
- **Respuesta:** Alicuota de IVA encontrada

### Crear Nueva Alicuota de IVA
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/alicuotaiva/nueva`
- **Descripción:** Crea una nueva alícuota de IVA
- **Parámetros:** Body con datos de la alícuota de IVA
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "porcentaje": 5.0,
  "descripcion": "IVA 5% para productos básicos",
  "activa": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Alicuota de IVA
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/alicuotaiva/editar`
- **Descripción:** Actualiza una alícuota de IVA existente
- **Parámetros:** Body con datos de la alícuota de IVA
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "porcentaje": 5.0,
  "descripcion": "IVA 5% para productos básicos y esenciales",
  "activa": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📄 TIPOS DE FACTURAS

### Obtener Todos los Tipos de Factura
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/tiposfacturas/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los tipos de factura
- **Parámetros:** Ninguno
- **Respuesta:** Lista de tipos de factura

### Obtener Tipo de Factura por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/tiposfacturas/obtener/{id}`
- **Descripción:** Obtiene un tipo de factura específico por su ID
- **Parámetros:** `{id}` - ID del tipo de factura
- **Respuesta:** Tipo de factura encontrado

### Crear Nuevo Tipo de Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/tiposfacturas/nuevo`
- **Descripción:** Crea un nuevo tipo de factura
- **Parámetros:** Body con datos del tipo de factura
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "codigo": "FAC",
  "nombre": "Factura A",
  "descripcion": "Factura A para Responsables Inscriptos",
  "activo": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Tipo de Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/tiposfacturas/editar`
- **Descripción:** Actualiza un tipo de factura existente
- **Parámetros:** Body con datos del tipo de factura
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "codigo": "FAC",
  "nombre": "Factura A",
  "descripcion": "Factura A para Responsables Inscriptos con IVA discriminado",
  "activo": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📊 ESTADOS DE FACTURA

### Obtener Todos los Estados de Factura
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/estadosfactura/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los estados de factura
- **Parámetros:** Ninguno
- **Respuesta:** Lista de estados de factura

### Obtener Estado de Factura por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/estadosfactura/obtener/{id}`
- **Descripción:** Obtiene un estado de factura específico por su ID
- **Parámetros:** `{id}` - ID del estado de factura
- **Respuesta:** Estado de factura encontrado

### Crear Nuevo Estado de Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/estadosfactura/nuevo`
- **Descripción:** Crea un nuevo estado de factura
- **Parámetros:** Body con datos del estado de factura
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "ENVIADA",
  "descripcion": "Factura enviada al cliente",
  "activo": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Estado de Factura
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/estadosfactura/editar`
- **Descripción:** Actualiza un estado de factura existente
- **Parámetros:** Body con datos del estado de factura
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "ENVIADA",
  "descripcion": "Factura enviada al cliente por email",
  "activo": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 👥 PERFILES

### Obtener Todos los Perfiles
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/perfiles/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los perfiles
- **Parámetros:** Ninguno
- **Respuesta:** Lista de perfiles

### Obtener Perfil por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/perfiles/obtener/{id}`
- **Descripción:** Obtiene un perfil específico por su ID
- **Parámetros:** `{id}` - ID del perfil
- **Respuesta:** Perfil encontrado

### Crear Nuevo Perfil
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/perfiles/nuevo`
- **Descripción:** Crea un nuevo perfil
- **Parámetros:** Body con datos del perfil
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "nombre": "SUPERVISOR",
  "descripcion": "Supervisor de sucursal con permisos extendidos",
  "activo": true,
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

### Editar Perfil
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/perfiles/editar`
- **Descripción:** Actualiza un perfil existente
- **Parámetros:** Body con datos del perfil
- **Respuesta:** Confirmación de actualización

**Ejemplo de Body:**
```json
{
  "Id": 1,
  "nombre": "SUPERVISOR",
  "descripcion": "Supervisor de sucursal con permisos extendidos y reportes",
  "activo": true,
  "fechaLog": "2025-01-15T11:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📝 EVENTOS LOG

### Obtener Todos los Eventos Log
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/eventoslog/obtener-todos`
- **Descripción:** Obtiene la lista completa de todos los eventos log
- **Parámetros:** Ninguno
- **Respuesta:** Lista de eventos log

### Obtener Evento Log por ID
- **URL:** `GET https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/eventoslog/obtener/{id}`
- **Descripción:** Obtiene un evento log específico por su ID
- **Parámetros:** `{id}` - ID del evento log
- **Respuesta:** Evento log encontrado

### Crear Nuevo Evento Log
- **URL:** `POST https://muebleria-lp-d6agethaf7g5dsh2.brazilsouth-01.azurewebsites.net/eventoslog/nuevo`
- **Descripción:** Crea un nuevo evento log
- **Parámetros:** Body con datos del evento log
- **Respuesta:** Confirmación de creación

**Ejemplo de Body:**
```json
{
  "tipoEvento": "LOGIN",
  "descripcion": "Usuario admin@antonionovoa.com inició sesión",
  "idUsuario": 1,
  "fechaEvento": "2025-01-15T10:30:00",
  "ipOrigen": "192.168.1.100",
  "fechaCreacion": "2025-01-15T10:30:00",
  "userLog": "admin@antonionovoa.com"
}
```

---

## 📋 NOTAS IMPORTANTES

### Autenticación
- La mayoría de endpoints requieren autenticación previa
- Usar el endpoint de autenticación para obtener credenciales válidas
- Incluir el token de autenticación en los headers de las peticiones

### CORS
- Todos los endpoints tienen CORS habilitado para `*`
- Se permiten todas las cabeceras y métodos

### Respuestas
- **200 OK:** Operación exitosa
- **201 Created:** Recurso creado exitosamente
- **400 Bad Request:** Error en los datos enviados
- **401 Unauthorized:** No autenticado
- **404 Not Found:** Recurso no encontrado
- **500 Internal Server Error:** Error interno del servidor

### Formato de Datos
- **GET:** No requiere body
- **POST:** Requiere body en formato JSON
- **Parámetros de URL:** Se especifican en la ruta con `{parametro}`

---

**Desarrollado para:** Antonio Novoa e Hijo - Mueblería  
**Ubicación:** Calle 12 #1406 entre 61 y 62 - La Plata  
**Soporte Técnico:** PCFix LP - pcfixlp@gmail.com
