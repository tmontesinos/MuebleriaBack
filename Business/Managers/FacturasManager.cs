using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Business.Entidades;
using Data.Repositorio;
using Entities.Entidades;
using Newtonsoft.Json.Linq;
using log4net;


namespace Business.Managers
{
    public class FacturasManager
    {
        private readonly FacturasRepositorio repositorio;
        private static readonly ILog log4 = LogManager.GetLogger(typeof(FacturasManager));
        
        public FacturasManager()
        {
            repositorio = new FacturasRepositorio();
        }


        public Facturas Obtener(int id)
        {
            Facturas respuesta = null;
            try
            {
                log4.Info($"Obteniendo factura con ID: {id}");
                var generado = repositorio.Obtener(id);
                if (generado != null)
                {
                    respuesta = generado;
                    log4.Info($"Factura {id} obtenida exitosamente");
                }
                else
                {
                    log4.Warn($"No se encontró la factura con ID: {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener factura {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        //CRUD
        public bool Generar(FacturaDTO datos)
        {
            bool respuesta = false;
            DateTime fechaInicio = DateTime.Now;
            
            try
            {
                log4.Info($"Iniciando generación de factura. Cliente: {datos.idCliente}, Total: {datos.total}");
                
                // Validar datos de entrada
                if (datos == null)
                {
                    log4.Error("Los datos de la factura no pueden ser nulos");
                    return false;
                }
                
                if (datos.detalle == null || datos.detalle.Count == 0)
                {
                    log4.Error("La factura debe tener al menos un detalle");
                    return false;
                }
                
                // Delegar la generación a TuFacturaAppManager
                TuFacturaAppManager tuFacturaApp = new TuFacturaAppManager();
                var respuestaProceso = tuFacturaApp.Generar(datos);
                
                if (respuestaProceso != null && respuestaProceso.errores.Count == 0)
                {       
                    // Armar la factura con los datos de TuFacturaApp
                    var factura = this.ArmarFactura(datos, respuestaProceso.cae, respuestaProceso.pdf);
                    
                    // Actualizar campos de TuFacturaApp
                    factura.EstadoTuFacturaApp = respuestaProceso.estado;
                    factura.FechaSincronizacionTuFacturaApp = DateTime.Now;
                    factura.SincronizadoTuFacturaApp = true;
                    factura.ErrorTuFacturaApp = null;
                    factura.IntentosSincronizacion = 0;
                    
                    if (repositorio.Insertar(factura))
                    {
                        // Insertar detalles y tributos
                        FacturaDetalleManager facturaDetalle = new FacturaDetalleManager();
                        FacturaTributoManager facturaTributo = new FacturaTributoManager();
                        var generado = repositorio.ObtenerUltimoRegistro();
                        
                        if (generado != null)
                        {
                            bool detallesInsertados = facturaDetalle.Insertar(generado.Id, datos.detalle, datos.log);
                            bool tributosInsertados = facturaTributo.Insertar(generado.Id, datos.tributo, datos.log);
                            
                            if (detallesInsertados && tributosInsertados)
                            {
                                respuesta = true;
                                log4.Info($"Factura generada exitosamente. ID: {generado.Id}, CAE: {respuestaProceso.cae}");
                            }
                            else
                            {
                                log4.Error($"Error al insertar detalles o tributos para factura {generado.Id}");
                            }
                        }
                        else
                        {
                            log4.Error("No se pudo obtener el registro recién insertado");
                        }
                    }
                    else
                    {
                        log4.Error("Error al insertar factura en base de datos local");
                    }
                }
                else
                {
                    string errores = respuestaProceso?.errores != null ? string.Join(", ", respuestaProceso.errores) : "Error desconocido";
                    log4.Error($"Error al generar factura en TuFacturaApp: {errores}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al generar factura: {ex.Message}", ex);
                throw;
            }
            
            TimeSpan duracion = DateTime.Now - fechaInicio;
            log4.Info($"Generación de factura finalizada. Duración: {duracion.TotalSeconds:F2} segundos. Resultado: {(respuesta ? "EXITOSO" : "FALLIDO")}");
            
            return respuesta;
        }
        
        public bool Cancelar(ActualizarEstados datos)
        {
            bool respuesta = false;
            DateTime fechaInicio = DateTime.Now;
            
            try
            {
                log4.Info($"Iniciando proceso de cancelación para factura: {datos.id}");
                
                // Obtener la factura actual para validar su estado
                var facturaActual = this.Obtener(datos.id);
                if (facturaActual == null)
                {
                    log4.Error($"No se encontró la factura con ID {datos.id}");
                    return false;
                }

                // Validar que la factura no esté ya cancelada
                EstadosFacturaManager estadosFactura = new EstadosFacturaManager();
                var estadoCancelado = estadosFactura.ObtenerPorNombre("CANCELADO");
                if (estadoCancelado == null)
                {
                    log4.Error($"No se encontró el estado CANCELADO en el sistema");
                    return false;
                }
                
                if (facturaActual.idEstado == estadoCancelado.Id)
                {
                    log4.Warn($"La factura {datos.id} ya está cancelada. Estado actual: {facturaActual.idEstado}");
                    return true; // Retornamos true porque ya está en el estado deseado
                }

                log4.Info($"Iniciando cancelación de factura {datos.id}. Estado actual: {facturaActual.idEstado}. Usuario: {datos.log?.userLog ?? "Sistema"}");

                // PASO 1: Cancelar en TuFacturaApp (delegado a TuFacturaAppManager)
                bool cancelacionTuFacturaApp = this.CancelarEnTuFacturaApp(datos.id, datos.log);
                if (!cancelacionTuFacturaApp)
                {
                    log4.Warn($"No se pudo cancelar la factura {datos.id} en TuFacturaApp. Continuando con cancelación local.");
                    // Continuamos con la cancelación local pero registramos el error
                }

                // PASO 2: Actualizar estado en base de datos local
                if (this.ActualizarEstadoFactura(datos.id, estadoCancelado.Id, datos.log))
                {
                    log4.Info($"Estado de factura {datos.id} actualizado a CANCELADO en base de datos local");

                    // PASO 3: Cancelar detalles de factura
                    FacturaDetalleManager facturaDetalle = new FacturaDetalleManager();
                    bool detallesCancelados = facturaDetalle.Cancelar(datos.id, datos.log);
                    
                    if (detallesCancelados)
                    {
                        log4.Info($"Detalles de factura {datos.id} cancelados exitosamente");
                    }
                    else
                    {
                        log4.Error($"No se pudieron cancelar los detalles de la factura {datos.id}");
                    }

                    // PASO 4: Cancelar tributos de factura
                    FacturaTributoManager facturaTributo = new FacturaTributoManager();
                    bool tributosCancelados = facturaTributo.Cancelar(datos.id, datos.log);
                    
                    if (tributosCancelados)
                    {
                        log4.Info($"Tributos de factura {datos.id} cancelados exitosamente");
                    }
                    else
                    {
                        log4.Error($"No se pudieron cancelar los tributos de la factura {datos.id}");
                    }

                    // PASO 5: Generar nota de crédito
                    var notaCredito = ArmarNotaDeCredito(datos.id, datos.log);
                    if (notaCredito != null)
                    {
                        bool notaCreditoGenerada = this.Generar(notaCredito);
                        if (notaCreditoGenerada)
                        {
                            log4.Info($"Nota de crédito generada exitosamente para factura {datos.id}");
                            respuesta = true;
                        }
                        else
                        {
                            log4.Error($"No se pudo generar la nota de crédito para la factura {datos.id}");
                        }
                    }
                    else
                    {
                        log4.Error($"No se pudo armar la nota de crédito para la factura {datos.id}");
                    }
                }
                else
                {
                    log4.Error($"No se pudo actualizar el estado de la factura {datos.id}");
                }

                // Registrar resultado final
                TimeSpan duracion = DateTime.Now - fechaInicio;
                string resultadoFinal = respuesta ? "EXITOSO" : "FALLIDO";
                log4.Info($"Cancelación de factura {datos.id} finalizada con resultado: {resultadoFinal}. Duración: {duracion.TotalSeconds:F2} segundos");
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción durante la cancelación de factura {datos.id}: {ex.Message}", ex);
                throw;
            }
            
            return respuesta;
        }

        /// <summary>
        /// Cancela una factura en TuFacturaApp (delegado a TuFacturaAppManager)
        /// </summary>
        /// <param name="idFactura">ID de la factura a cancelar</param>
        /// <param name="log">Información de logging</param>
        /// <returns>True si la cancelación fue exitosa, False en caso contrario</returns>
        private bool CancelarEnTuFacturaApp(int idFactura, Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Iniciando cancelación de factura {idFactura} en TuFacturaApp");
                
                // Delegar la cancelación a TuFacturaAppManager
                TuFacturaAppManager tuFacturaApp = new TuFacturaAppManager();
                var resultadoCancelacion = tuFacturaApp.Cancelar(idFactura, "Cancelación solicitada por el cliente");
                
                if (resultadoCancelacion != null && resultadoCancelacion.errores.Count == 0)
                {
                    respuesta = true;
                    log4.Info($"Factura {idFactura} cancelada exitosamente en TuFacturaApp. CAE: {resultadoCancelacion.cae}, Estado: {resultadoCancelacion.estado}");
                    
                    // Actualizar campos de cancelación en la factura local
                    var factura = this.Obtener(idFactura);
                    if (factura != null)
                    {
                        factura.CAECancelacion = resultadoCancelacion.cae;
                        factura.FechaCancelacionAFIP = DateTime.Now;
                        factura.EstadoTuFacturaApp = resultadoCancelacion.estado;
                        factura.MotivoCancelacion = "Cancelación solicitada por el cliente";
                        factura.SincronizadoTuFacturaApp = true;
                        factura.ErrorTuFacturaApp = null;
                        
                        // Aquí se debería actualizar la factura en la base de datos
                        // repositorio.Actualizar(factura);
                        log4.Info($"Campos de cancelación actualizados para factura {idFactura}");
                    }
                    else
                    {
                        log4.Warn($"No se pudo obtener la factura {idFactura} para actualizar campos de cancelación");
                    }
                }
                else
                {
                    string errores = resultadoCancelacion?.errores != null ? string.Join(", ", resultadoCancelacion.errores) : "Error desconocido";
                    log4.Error($"Error al cancelar factura {idFactura} en TuFacturaApp: {errores}");
                    
                    // Actualizar campos de error en la factura local
                    var factura = this.Obtener(idFactura);
                    if (factura != null)
                    {
                        factura.SincronizadoTuFacturaApp = false;
                        factura.ErrorTuFacturaApp = errores;
                        factura.IntentosSincronizacion = (factura.IntentosSincronizacion ?? 0) + 1;
                        
                        // Aquí se debería actualizar la factura en la base de datos
                        // repositorio.Actualizar(factura);
                        log4.Info($"Campos de error actualizados para factura {idFactura}");
                    }
                    else
                    {
                        log4.Warn($"No se pudo obtener la factura {idFactura} para actualizar campos de error");
                    }
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al cancelar factura {idFactura} en TuFacturaApp: {ex.Message}", ex);
            }
            
            return respuesta;
        }

        /// <summary>
        /// Sincroniza el estado de una factura con TuFacturaApp
        /// </summary>
        /// <param name="idFactura">ID de la factura a sincronizar</param>
        /// <returns>True si la sincronización fue exitosa</returns>
        public bool SincronizarEstadoConTuFacturaApp(int idFactura)
        {
            try
            {
                log4.Info($"Iniciando sincronización de estado de factura {idFactura} con TuFacturaApp");
                
                var factura = this.Obtener(idFactura);
                if (factura == null)
                {
                    log4.Error($"No se encontró la factura {idFactura} para sincronizar");
                    return false;
                }

                // Delegar la sincronización a TuFacturaAppManager
                TuFacturaAppManager tuFacturaApp = new TuFacturaAppManager();
                bool sincronizacionExitosa = tuFacturaApp.SincronizarEstado(factura);
                
                if (sincronizacionExitosa)
                {
                    // Aquí se debería actualizar la factura en la base de datos
                    // repositorio.Actualizar(factura);
                    log4.Info($"Factura {idFactura} sincronizada exitosamente con TuFacturaApp. Estado: {factura.EstadoTuFacturaApp}");
                }
                else
                {
                    log4.Error($"Error al sincronizar factura {idFactura} con TuFacturaApp: {factura.ErrorTuFacturaApp}");
                }
                
                return sincronizacionExitosa;
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al sincronizar factura {idFactura}: {ex.Message}", ex);
                return false;
            }
        }
        
        public bool ActualizarEstadoFactura(int id,int idEstado,Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Actualizando estado de factura {id} a estado {idEstado}");
                
                EstadosFacturaManager estadosFactura = new EstadosFacturaManager();
                var estado = estadosFactura.Obtener(idEstado);
                
                if (estado == null)
                {
                    log4.Error($"No se encontró el estado con ID {idEstado}");
                    return false;
                }
                
                if (repositorio.ActualizarEstadoFactura(id, estado.Id, log?.userLog ?? "Sistema", log?.fechaLog ?? DateTime.Now))
                {
                    respuesta = true;
                    log4.Info($"Estado de factura {id} actualizado exitosamente a {estado.nombre}");
                }
                else
                {
                    log4.Error($"Error al actualizar estado de factura {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de factura {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        //AUXILIARES
        public Facturas ArmarFactura(FacturaDTO datos,string cae,string pdf) // ENCARGADA DE ARMAR PARA EL GUARDADO
        {
            Facturas respuesta = null;
            try
            {
                log4.Info($"Armando factura para cliente: {datos.idCliente}, Total: {datos.total}, CAE: {cae}");
                
                var factura = new Facturas{
                    idEstado          = datos.idEstado,
                    idTipoComprobante = datos.idTipoComprobante,
                    idCliente         = datos.idCliente,
                    fecha             = datos.fecha,
                    total             = datos.total,
                    CAE               = cae,
                    PDF               = pdf,
                    userLog           = datos.log?.userLog  ?? "Sistema",
                    fechaLog          = datos.log?.fechaLog ?? DateTime.Now,
                    // Campos de TuFacturaApp inicializados
                    SincronizadoTuFacturaApp = false,
                    IntentosSincronizacion = 0,
                    // Campos adicionales inicializados
                    EstadoTuFacturaApp = "PENDIENTE",
                    ErrorTuFacturaApp = null
                };
                respuesta = factura;
                
                log4.Info($"Factura armada exitosamente para cliente: {datos.idCliente}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar factura para cliente {datos.idCliente}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
    
        public FacturaDTO ArmarNotaDeCredito(int id,Logs log)
        {
            FacturaDTO respuesta = null;
            try
            {
                log4.Info($"Armando nota de crédito para factura: {id}");
                
                var generado = this.Obtener(id);
                if (generado == null)
                {
                    log4.Error($"No se encontró la factura {id} para generar nota de crédito");
                    return null;
                }

                TiposFacturasManager tiposFacturas   = new TiposFacturasManager();
                FacturaDetalleManager facturaDetalle = new FacturaDetalleManager();
                FacturaTributoManager facturaTributo = new FacturaTributoManager();
                
                var factura = tiposFacturas.Obtener(generado.idTipoComprobante);
                if (factura == null)
                {
                    log4.Error($"No se encontró el tipo de comprobante {generado.idTipoComprobante} para factura {id}");
                    return null;
                }
                
                var prefijo = this.ObtenerPrefijoNotaCredito(factura.prefijo);
                if (string.IsNullOrEmpty(prefijo))
                {
                    log4.Error($"No se pudo obtener el prefijo de nota de crédito para {factura.prefijo}");
                    return null;
                }
                
                var comprobante = tiposFacturas.ObtenerPorPrefijo(prefijo);
                if (comprobante == null)
                {
                    log4.Error($"No se encontró el tipo de comprobante con prefijo {prefijo}");
                    return null;
                }
                
                var detalle = facturaDetalle.ObtenerDetalleDTO(id);
                var tributo = facturaTributo.ObtenerTributoDTO(id);
                
                respuesta = new FacturaDTO{
                    idTipoComprobante = comprobante.Id,
                    idCliente         = generado.idCliente,
                    fecha             = DateTime.Now, // Fecha actual para la nota de crédito
                    total             = generado.total,
                    detalle           = detalle,
                    tributo           = tributo,
                    log = log
                };
                
                log4.Info($"Nota de crédito armada exitosamente para factura: {id}, Tipo: {comprobante.nombre}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar nota de crédito para factura {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        //OBTENER POR PREFIJO
        public string ObtenerPrefijoNotaCredito(string prefijo)
        {
            string respuesta = string.Empty;
            try
            {
                log4.Info($"Obteniendo prefijo de nota de crédito para: {prefijo}");
                
                switch (prefijo)
                {
                    case "FACTURA_A":
                        respuesta = "NOTA_DE_CREDITO_A";
                        break;
                    case "FACTURA_B":
                        respuesta = "NOTA_DE_CREDITO_B";
                        break;
                    case "FACTURA_C":
                        respuesta = "NOTA_DE_CREDITO_C";
                        break;
                    case "FACTURA_M":
                        respuesta = "NOTA_DE_CREDITO_M";
                        break;
                    case "FACTURA_E":
                        respuesta = "NOTA_DE_CREDITO_E";
                        break;
                    case "TICKET_A":
                        respuesta = "TICKET_NOTA_DE_CREDITO_A";
                        break;
                    case "TICKET_B":
                        respuesta = "TICKET_NOTA_DE_CREDITO_B";
                        break;
                    case "TICKET_C":
                        respuesta = "TICKET_NOTA_DE_CREDITO_C";
                        break;
                    default:
                        log4.Warn($"Prefijo no reconocido para nota de crédito: {prefijo}");
                        break;
                }
                
                if (!string.IsNullOrEmpty(respuesta))
                {
                    log4.Info($"Prefijo de nota de crédito obtenido: {prefijo} -> {respuesta}");
                }
                else
                {
                    log4.Warn($"No se pudo obtener prefijo de nota de crédito para: {prefijo}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener prefijo de nota de crédito para {prefijo}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
    }
}
