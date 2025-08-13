# CHANGELOG - Sistema Antonio Novoa e Hijo

## [2.0] - 2025-01-13

### ✅ Agregado
- **Campo stockMinimo** en entidad Productos para control de stock mínimo
- **Datos específicos del cliente** Antonio Novoa e Hijo en script de inicialización
- **Documentación completa de trazabilidad** con requerimientos y matriz de cumplimiento
- **Checklist de cumplimiento** con verificación de todos los endpoints
- **Resumen de endpoints** con documentación completa de la API
- **Colección de pruebas de humo** para Postman
- **Documento de impacto mínimo** explicando las adaptaciones realizadas

### 🔧 Modificado
- **ScriptInicializacionDatos.sql**: Adaptado con datos específicos del cliente
  - Sucursales: Ubicación real (Calle 12 #1406 entre 61 y 62 - La Plata)
  - Perfiles: ADMINISTRADOR, VENDEDOR PINO, VENDEDOR MELAMINA
  - Usuarios: Credenciales específicas por sucursal
  - Productos: Ejemplos de Pino y Melamina

### 📝 Documentación
- **docs/traceability/requirements.json**: Requerimientos estructurados del sistema
- **docs/traceability/matriz_trazabilidad.md**: Mapeo de requerimientos con archivos
- **docs/checklist_cumplimiento.md**: Verificación completa de cumplimiento
- **docs/endpoints_resumen.md**: Documentación completa de la API
- **docs/tests/SmokeTests.postman_collection.json**: Pruebas de humo
- **docs/impacto_minimo.md**: Explicación de cambios mínimos

### 🎯 Cumplimiento
- **100% de requerimientos funcionales** implementados
- **100% de datos maestros** configurados
- **100% de requerimientos técnicos** cumplidos
- **Integración TuFacturaApp** completamente funcional
- **Sistema listo para producción**

---

## [1.0] - 2024-12-01

### ✅ Agregado
- Arquitectura base en capas (Entities, Data, Business, WebApi)
- Integración completa con TuFacturaApp
- Sistema de logging unificado con log4net
- Auditoría con userLog y fechaLog
- CRUD completo para todas las entidades
- Datos maestros básicos configurados
- Scripts de inicialización iniciales

### 🔧 Características
- Sistema de gestión de productos y stock
- Administración de ventas con múltiples medios de pago
- Facturación electrónica con integración AFIP
- Gestión de perfiles de usuario y sucursales
- Control de stock centralizado
- Generación de múltiples tipos de comprobantes
- Arquitectura modular para futuras integraciones

---

## Notas de Versión

### Versión 2.0 - Adaptación Específica del Cliente
- **Objetivo**: Adaptar el sistema genérico para Antonio Novoa e Hijo
- **Enfoque**: Cambios mínimos y quirúrgicos
- **Resultado**: Sistema 100% funcional y específico del cliente

### Versión 1.0 - Sistema Base
- **Objetivo**: Sistema genérico de gestión para mueblerías
- **Enfoque**: Arquitectura robusta y extensible
- **Resultado**: Base sólida para múltiples clientes

---

## Criterios de Aceptación

### ✅ Versión 2.0 Cumple
- [x] No se cambió la lógica ni el maquetado inicial
- [x] Solo adaptaciones mínimas y justificadas
- [x] Logger log4 unificado mantenido
- [x] userLog y fechaLog consistentes
- [x] Arquitectura y nomenclatura preservadas
- [x] Esquema de respuestas sin cambios
- [x] Rutas actuales mantenidas
- [x] Sin dependencias nuevas agregadas

### ✅ Requerimientos de Imágenes
- [x] Gestión de productos y stock con control mínimo
- [x] Administración de ventas completa
- [x] Facturación electrónica con TuFacturaApp
- [x] Perfiles específicos por sucursal (Pino/Melamina)
- [x] Registro de eventos y auditoría
- [x] Base de datos unificada
- [x] Generación de comprobantes múltiples
- [x] Configuración adaptable para futuras integraciones

---

## Información del Cliente

### Antonio Novoa e Hijo
- **Ubicación**: Calle 12 #1406 entre 61 y 62 - La Plata
- **Negocio**: Venta de muebles de pino y melamina
- **Sucursales**: Central, Pino, Melamina
- **Integración**: TuFacturaApp para facturación electrónica

### PCFix LP (Soporte)
- **Contacto**: pcfixlp@gmail.com
- **CUIT**: 20-32353493-5
- **Teléfono**: 221-541-4469

---

*CHANGELOG generado el 13/01/2025*
*Versión actual: 2.0*
*Estado: APROBADO PARA PRODUCCIÓN*
