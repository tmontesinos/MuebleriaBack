# Datos Maestros - Sistema de Gestión Antonio Novoa e Hijo

## Documentación completa de datos maestros para la integración con TuFacturaApp

Este documento contiene todos los datos maestros necesarios para poblar la base de datos del sistema de gestión y asegurar su correcto funcionamiento.

---

## TIPOS DE COMPROBANTES (TiposFacturas)

### Facturas Electrónicas
- **nombre**: Factura A
- **prefijo**: FACTURA_A

- **nombre**: Factura B
- **prefijo**: FACTURA_B

- **nombre**: Factura C
- **prefijo**: FACTURA_C

- **nombre**: Factura M
- **prefijo**: FACTURA_M

- **nombre**: Factura E
- **prefijo**: FACTURA_E

### Notas de Crédito
- **nombre**: Nota de Crédito A
- **prefijo**: NOTA_DE_CREDITO_A

- **nombre**: Nota de Crédito B
- **prefijo**: NOTA_DE_CREDITO_B

- **nombre**: Nota de Crédito C
- **prefijo**: NOTA_DE_CREDITO_C

- **nombre**: Nota de Crédito M
- **prefijo**: NOTA_DE_CREDITO_M

- **nombre**: Nota de Crédito E
- **prefijo**: NOTA_DE_CREDITO_E

### Notas de Débito
- **nombre**: Nota de Débito A
- **prefijo**: NOTA_DE_DEBITO_A

- **nombre**: Nota de Débito B
- **prefijo**: NOTA_DE_DEBITO_B

- **nombre**: Nota de Débito C
- **prefijo**: NOTA_DE_DEBITO_C

- **nombre**: Nota de Débito M
- **prefijo**: NOTA_DE_DEBITO_M

- **nombre**: Nota de Débito E
- **prefijo**: NOTA_DE_DEBITO_E

### Tickets
- **nombre**: Ticket A
- **prefijo**: TICKET_A

- **nombre**: Ticket B
- **prefijo**: TICKET_B

- **nombre**: Ticket C
- **prefijo**: TICKET_C

- **nombre**: Ticket M
- **prefijo**: TICKET_M

- **nombre**: Ticket E
- **prefijo**: TICKET_E

### Tickets Notas de Crédito
- **nombre**: Ticket Nota de Crédito A
- **prefijo**: TICKET_NOTA_DE_CREDITO_A

- **nombre**: Ticket Nota de Crédito B
- **prefijo**: TICKET_NOTA_DE_CREDITO_B

- **nombre**: Ticket Nota de Crédito C
- **prefijo**: TICKET_NOTA_DE_CREDITO_C

- **nombre**: Ticket Nota de Crédito M
- **prefijo**: TICKET_NOTA_DE_CREDITO_M

- **nombre**: Ticket Nota de Crédito E
- **prefijo**: TICKET_NOTA_DE_CREDITO_E

### Tickets Notas de Débito
- **nombre**: Ticket Nota de Débito A
- **prefijo**: TICKET_NOTA_DE_DEBITO_A

- **nombre**: Ticket Nota de Débito B
- **prefijo**: TICKET_NOTA_DE_DEBITO_B

- **nombre**: Ticket Nota de Débito C
- **prefijo**: TICKET_NOTA_DE_DEBITO_C

- **nombre**: Ticket Nota de Débito M
- **prefijo**: TICKET_NOTA_DE_DEBITO_M

- **nombre**: Ticket Nota de Débito E
- **prefijo**: TICKET_NOTA_DE_DEBITO_E

### Comprobantes Especiales
- **nombre**: Recibo
- **prefijo**: RECIBO

- **nombre**: Presupuesto
- **prefijo**: PRESUPUESTO

- **nombre**: Remito
- **prefijo**: REMITO

- **nombre**: Orden de Compra
- **prefijo**: ORDEN_DE_COMPRA

### Comprobantes de Exportación
- **nombre**: Factura de Exportación
- **prefijo**: FACTURA_EXPORTACION

- **nombre**: Nota de Crédito de Exportación
- **prefijo**: NOTA_DE_CREDITO_EXPORTACION

- **nombre**: Nota de Débito de Exportación
- **prefijo**: NOTA_DE_DEBITO_EXPORTACION

### Comprobantes de Turismo
- **nombre**: Factura de Turismo
- **prefijo**: FACTURA_TURISMO

- **nombre**: Nota de Crédito de Turismo
- **prefijo**: NOTA_DE_CREDITO_TURISMO

- **nombre**: Nota de Débito de Turismo
- **prefijo**: NOTA_DE_DEBITO_TURISMO

---

## ESTADOS DE FACTURA (EstadosFactura)

- **nombre**: PENDIENTE
- **descripción**: Comprobante creado, pendiente de aprobación AFIP

- **nombre**: APROBADO
- **descripción**: Comprobante aprobado por AFIP

- **nombre**: RECHAZADO
- **descripción**: Comprobante rechazado por AFIP

- **nombre**: CANCELADO
- **descripción**: Comprobante cancelado en el sistema

- **nombre**: ERROR
- **descripción**: Error en la generación o sincronización

---

## ALICUOTAS DE IVA (AlicuotaIva)

- **nombre**: IVA 21%
- **porcentaje**: 21.00
- **descripción**: Alícuota general de IVA
- **activo**: true

- **nombre**: IVA 10.5%
- **porcentaje**: 10.50
- **descripción**: Alícuota reducida de IVA
- **activo**: true

- **nombre**: IVA 27%
- **porcentaje**: 27.00
- **descripción**: Alícuota aumentada de IVA
- **activo**: true

- **nombre**: IVA 0%
- **porcentaje**: 0.00
- **descripción**: Exento de IVA
- **activo**: true

- **nombre**: IVA 2.5%
- **porcentaje**: 2.50
- **descripción**: Alícuota mínima de IVA
- **activo**: true

---

## UNIDADES DE MEDIDA (UnidadMedida)

- **nombre**: Unidad
- **descripción**: Unidad individual

- **nombre**: Kilogramo
- **descripción**: Unidad de peso en kilogramos

- **nombre**: Gramo
- **descripción**: Unidad de peso en gramos

- **nombre**: Litro
- **descripción**: Unidad de volumen en litros

- **nombre**: Metro
- **descripción**: Unidad de longitud en metros

- **nombre**: Metro Cuadrado
- **descripción**: Unidad de superficie en metros cuadrados

- **nombre**: Metro Cúbico
- **descripción**: Unidad de volumen en metros cúbicos

- **nombre**: Par
- **descripción**: Unidad de par de elementos

- **nombre**: Docena
- **descripción**: Unidad de doce elementos

- **nombre**: Caja
- **descripción**: Unidad de caja

- **nombre**: Paquete
- **descripción**: Unidad de paquete

- **nombre**: Rollo
- **descripción**: Unidad de rollo

---

## MEDIOS DE PAGO (MediosPagos)

- **nombre**: Efectivo
- **descripción**: Pago en efectivo

- **nombre**: Tarjeta de Débito
- **descripción**: Pago con tarjeta de débito

- **nombre**: Tarjeta de Crédito
- **descripción**: Pago con tarjeta de crédito

- **nombre**: Transferencia Bancaria
- **descripción**: Pago por transferencia bancaria

- **nombre**: Cheque
- **descripción**: Pago con cheque

- **nombre**: Depósito Bancario
- **descripción**: Pago por depósito bancario

- **nombre**: Mercado Pago
- **descripción**: Pago a través de Mercado Pago

- **nombre**: PayPal
- **descripción**: Pago a través de PayPal

- **nombre**: Cuenta Corriente
- **descripción**: Pago a cuenta corriente

---

## CATEGORÍAS DE PRODUCTOS (Categoria)

- **nombre**: Muebles de Living
- **descripción**: Muebles para sala de estar

- **nombre**: Muebles de Dormitorio
- **descripción**: Muebles para habitaciones

- **nombre**: Muebles de Cocina
- **descripción**: Muebles para cocina

- **nombre**: Muebles de Oficina
- **descripción**: Muebles para oficina

- **nombre**: Muebles de Jardín
- **descripción**: Muebles para exteriores

- **nombre**: Colchones
- **descripción**: Colchones y somieres

- **nombre**: Almohadas
- **descripción**: Almohadas y almohadones

- **nombre**: Sábanas
- **descripción**: Sábanas y ropa de cama

- **nombre**: Cortinas
- **descripción**: Cortinas y persianas

- **nombre**: Alfombras
- **descripción**: Alfombras y tapetes

- **nombre**: Iluminación
- **descripción**: Lámparas y accesorios de iluminación

- **nombre**: Decoración
- **descripción**: Artículos de decoración

---

## PERFILES DE USUARIO (Perfiles)

- **nombre**: Administrador
- **descripción**: Acceso completo al sistema

- **nombre**: Vendedor
- **descripción**: Acceso a ventas y clientes

- **nombre**: Cajero
- **descripción**: Acceso a caja y pagos

- **nombre**: Almacén
- **descripción**: Acceso a inventario y stock

- **nombre**: Contador
- **descripción**: Acceso a facturación y reportes

- **nombre**: Supervisor
- **descripción**: Acceso de supervisión general

---

## SUCURSALES (Sucursales)

- **nombre**: Sucursal Central
- **direccion**: Av. Principal 1234
- **telefono**: 011-1234-5678
- **email**: central@antonionovoa.com
- **activa**: true
- **tipoProducto**: General

- **nombre**: Sucursal Norte
- **direccion**: Calle Norte 567
- **telefono**: 011-2345-6789
- **email**: norte@antonionovoa.com
- **activa**: true
- **tipoProducto**: General

- **nombre**: Sucursal Sur
- **direccion**: Av. Sur 890
- **telefono**: 011-3456-7890
- **email**: sur@antonionovoa.com
- **activa**: true
- **tipoProducto**: General

---

## USUARIOS INICIALES (Usuarios)

- **correo**: admin@antonionovoa.com
- **password**: Admin123!
- **apellidoYnombre**: Administrador Sistema
- **telefono**: 011-1111-1111
- **idPerfil**: 1 (Administrador)
- **sucursal**: Sucursal Central
- **activo**: true

- **correo**: vendedor@antonionovoa.com
- **password**: Vendedor123!
- **apellidoYnombre**: Vendedor Principal
- **telefono**: 011-2222-2222
- **idPerfil**: 2 (Vendedor)
- **sucursal**: Sucursal Central
- **activo**: true

---

## CLIENTES DE PRUEBA (Clientes)

- **apellidoYnombre**: Consumidor Final
- **email**: consumidor@email.com
- **telefono**: 011-3333-3333
- **direccion**: Calle Test 123
- **localidad**: Buenos Aires
- **provincia**: Buenos Aires
- **codigoPostal**: 1001
- **cuit**: 20-00000000-0
- **tipoDocumento**: CUIT
- **numeroDocumento**: 20000000000
- **condicionIva**: Consumidor Final

- **apellidoYnombre**: Empresa Test S.A.
- **email**: empresa@test.com
- **telefono**: 011-4444-4444
- **direccion**: Av. Empresa 456
- **localidad**: Buenos Aires
- **provincia**: Buenos Aires
- **codigoPostal**: 1002
- **cuit**: 30-12345678-9
- **tipoDocumento**: CUIT
- **numeroDocumento**: 30123456789
- **condicionIva**: Responsable Inscripto

---

## PRODUCTOS DE PRUEBA (Productos)

- **codigo**: PROD001
- **nombre**: Sofá 3 Cuerpos
- **descripcion**: Sofá de 3 cuerpos en tela
- **precio**: 150000.00
- **stock**: 10
- **stockMinimo**: 2
- **idCategoria**: 1 (Muebles de Living)
- **idUnidadMedida**: 1 (Unidad)

- **codigo**: PROD002
- **nombre**: Mesa de Centro
- **descripcion**: Mesa de centro de madera
- **precio**: 45000.00
- **stock**: 15
- **stockMinimo**: 3
- **idCategoria**: 1 (Muebles de Living)
- **idUnidadMedida**: 1 (Unidad)

- **codigo**: PROD003
- **nombre**: Colchón 2 Plazas
- **descripcion**: Colchón de 2 plazas ortopédico
- **precio**: 80000.00
- **stock**: 8
- **stockMinimo**: 2
- **idCategoria**: 6 (Colchones)
- **idUnidadMedida**: 1 (Unidad)

---

## NOTAS IMPORTANTES

1. **Orden de Inserción**: Los datos deben insertarse en el siguiente orden:
   - EstadosFactura
   - TiposFacturas
   - AlicuotaIva
   - UnidadMedida
   - MediosPagos
   - Categoria
   - Perfiles
   - Sucursales
   - Usuarios
   - Clientes
   - Productos

2. **Validaciones**: 
   - Todos los campos obligatorios deben estar completos
   - Los porcentajes de IVA deben estar entre 0 y 100
   - Los precios deben ser positivos
   - Los stocks deben ser números enteros positivos

3. **Integración con TuFacturaApp**:
   - Los tipos de comprobantes deben coincidir exactamente con los prefijos de TuFacturaApp
   - Las alicuotas de IVA deben ser las estándar de Argentina
   - Los estados de factura deben seguir el flujo de AFIP

4. **Seguridad**:
   - Las contraseñas de usuarios deben ser seguras
   - Los usuarios deben tener permisos apropiados
   - Los datos sensibles deben estar protegidos

5. **Mantenimiento**:
   - Revisar regularmente los stocks mínimos
   - Actualizar precios según sea necesario
   - Mantener actualizada la información de clientes

---

## CÓDIGOS DE ESTADO

- **PENDIENTE**: Comprobante creado, pendiente de aprobación AFIP
- **APROBADO**: Comprobante aprobado por AFIP
- **RECHAZADO**: Comprobante rechazado por AFIP
- **CANCELADO**: Comprobante cancelado en el sistema
- **ERROR**: Error en la generación o sincronización

---

## FORMATOS DE FECHA

- **Formato de entrada**: yyyy-MM-dd
- **Formato de salida**: yyyy-MM-ddTHH:mm:ss
- **Zona horaria**: UTC-3 (Argentina)

---

## LÍMITES Y RESTRICCIONES

- **Monto máximo por comprobante**: $999,999,999.99
- **Cantidad máxima de items**: 1000 por comprobante
- **Longitud máxima de descripción**: 500 caracteres
- **Cantidad máxima de decimales**: 2 para montos, 4 para cantidades

---

*Documento generado automáticamente por el sistema de gestión*
*Última actualización: Enero 2025*
*Versión: 2.0*
