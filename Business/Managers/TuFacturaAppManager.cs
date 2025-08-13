using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Entidades;
using Entities.Entidades;
using RestSharp;
using log4net;

namespace Business.Managers
{
    public class TuFacturaAppManager
    {
        private static readonly string API_KEY       = ConfigurationManager.AppSettings["API_KEY"];
        private static readonly string API_TOKEN     = ConfigurationManager.AppSettings["API_TOKEN"];
        private static readonly string USER_TOKEN    = ConfigurationManager.AppSettings["USER_TOKEN"];
        private static readonly string WEBHOOK_TOKEN = ConfigurationManager.AppSettings["WEBHOOK_TOKEN"];
        private static readonly ILog log4 = LogManager.GetLogger(typeof(TuFacturaAppManager));

        /// <summary>
        /// Genera una factura en TuFacturaApp
        /// </summary>
        /// <param name="datos">Datos de la factura a generar</param>
        /// <returns>FacturaResponse con el resultado de la generación</returns>
        public FacturaResponse Generar(FacturaDTO datos)
        {
            FacturaResponse respuesta = new FacturaResponse { errores = new List<string>() };
            DateTime fechaInicio = DateTime.Now;
            
            try
            {
                log4.Info($"Iniciando generación de factura en TuFacturaApp. Cliente: {datos.idCliente}, Total: {datos.total}");
                
                var comprobante = this.ArmarComprobante(datos);
                log4.Debug($"Comprobante armado para TuFacturaApp: {Newtonsoft.Json.JsonConvert.SerializeObject(comprobante)}");
                
                var cliente = new RestClient("https://api.tufacturaapp.com/");
                var request = new RestRequest("facturas", Method.POST);
                
                // Agregar headers de autenticación
                request.AddHeader("x-api-key", API_KEY);
                request.AddHeader("x-api-token", API_TOKEN);
                request.AddHeader("x-user-token", USER_TOKEN);
                request.AddHeader("x-webhook-token", WEBHOOK_TOKEN);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(comprobante);
                
                log4.Debug($"Enviando solicitud a TuFacturaApp: POST https://api.tufacturaapp.com/facturas");
                
                // Ejecutar la solicitud
                var response = cliente.Execute(request);
                if (response != null && response.IsSuccessful)
                {
                    log4.Info($"Respuesta exitosa de TuFacturaApp. Status: {response.StatusCode}");
                    log4.Debug($"Contenido de respuesta: {response.Content}");
                    
                    // Deserializar la respuesta JSON a un diccionario para mayor flexibilidad
                    var data = SimpleJson.DeserializeObject<Dictionary<string, object>>(response.Content);
                    if (data != null) 
                    {
                        respuesta.cae = data.ContainsKey("cae") ? data["cae"]?.ToString() : null;
                        respuesta.pdf = data.ContainsKey("pdf") ? data["pdf"]?.ToString() : null;
                        respuesta.estado = data.ContainsKey("estado") ? data["estado"]?.ToString() : null;
                        respuesta.mensaje = data.ContainsKey("mensaje") ? data["mensaje"]?.ToString() : null;
                        respuesta.codigo_error = data.ContainsKey("codigo_error") ? data["codigo_error"]?.ToString() : null;
                        
                        // Si la respuesta incluye una lista de errores
                        if (data.ContainsKey("errores") && data["errores"] != null)
                        {
                            try
                            {
                                var erroresList = data["errores"] as List<object>;
                                if (erroresList != null)
                                {
                                    respuesta.errores = new List<string>();
                                    foreach (var err in erroresList)
                                    {
                                        respuesta.errores.Add(err.ToString());
                                    }
                                }
                            }
                            catch (Exception ex) 
                            { 
                                log4.Warn($"Error al procesar lista de errores de TuFacturaApp: {ex.Message}");
                            }
                        }
                        
                        if (respuesta.errores.Count == 0)
                        {
                            log4.Info($"Factura generada exitosamente en TuFacturaApp. CAE: {respuesta.cae}, Estado: {respuesta.estado}");
                        }
                        else
                        {
                            log4.Error($"Errores en respuesta de TuFacturaApp: {string.Join(", ", respuesta.errores)}");
                        }
                    }
                }
                else
                {
                    string errorMsg = $"Error en respuesta de TuFacturaApp. Status: {response?.StatusCode}, Content: {response?.Content}";
                    log4.Error(errorMsg);
                    
                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        log4.Error($"Contenido de error: {response.Content}");
                    }
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al generar factura en TuFacturaApp: {ex.Message}", ex);
                respuesta.errores.Add($"Error interno: {ex.Message}");
            }
            
            TimeSpan duracion = DateTime.Now - fechaInicio;
            log4.Info($"Generación de factura en TuFacturaApp finalizada. Duración: {duracion.TotalSeconds:F2} segundos. Errores: {respuesta.errores.Count}");
            
            return respuesta;
        }

        /// <summary>
        /// Cancela una factura en TuFacturaApp
        /// </summary>
        /// <param name="idFactura">ID de la factura a cancelar</param>
        /// <param name="motivoCancelacion">Motivo de la cancelación</param>
        /// <returns>FacturaResponse con el resultado de la cancelación</returns>
        public FacturaResponse Cancelar(int idFactura, string motivoCancelacion)
        {
            FacturaResponse respuesta = new FacturaResponse { errores = new List<string>() };
            DateTime fechaInicio = DateTime.Now;
            
            try
            {
                log4.Info($"Iniciando cancelación de factura {idFactura} en TuFacturaApp. Motivo: {motivoCancelacion}");
                
                if (string.IsNullOrEmpty(motivoCancelacion))
                {
                    string errorMsg = "El motivo de cancelación es obligatorio";
                    log4.Error(errorMsg);
                    respuesta.errores.Add(errorMsg);
                    return respuesta;
                }
                
                var datosCancelacion = this.ArmarDatosCancelacion(idFactura, motivoCancelacion);
                log4.Debug($"Datos de cancelación armados: {Newtonsoft.Json.JsonConvert.SerializeObject(datosCancelacion)}");
                
                var cliente = new RestClient("https://api.tufacturaapp.com/");
                var request = new RestRequest($"facturas/{idFactura}/cancelar", Method.POST);
                
                // Agregar headers de autenticación
                request.AddHeader("x-api-key", API_KEY);
                request.AddHeader("x-api-token", API_TOKEN);
                request.AddHeader("x-user-token", USER_TOKEN);
                request.AddHeader("x-webhook-token", WEBHOOK_TOKEN);
                request.AddHeader("Content-Type", "application/json");
                request.AddJsonBody(datosCancelacion);
                
                log4.Debug($"Enviando solicitud de cancelación a TuFacturaApp: POST https://api.tufacturaapp.com/facturas/{idFactura}/cancelar");
                
                // Ejecutar la solicitud
                var response = cliente.Execute(request);
                if (response != null && response.IsSuccessful)
                {
                    log4.Info($"Cancelación exitosa en TuFacturaApp. Status: {response.StatusCode}");
                    log4.Debug($"Contenido de respuesta: {response.Content}");
                    
                    // Deserializar la respuesta
                    var data = SimpleJson.DeserializeObject<Dictionary<string, object>>(response.Content);
                    if (data != null)
                    {
                        respuesta.cae = data.ContainsKey("cae_cancelacion") ? data["cae_cancelacion"]?.ToString() : null;
                        respuesta.estado = data.ContainsKey("estado") ? data["estado"]?.ToString() : null;
                        respuesta.mensaje = data.ContainsKey("mensaje") ? data["mensaje"]?.ToString() : null;
                        
                        // Procesar lista de errores si existe
                        if (data.ContainsKey("errores") && data["errores"] != null)
                        {
                            try
                            {
                                var erroresList = data["errores"] as List<object>;
                                if (erroresList != null)
                                {
                                    respuesta.errores = new List<string>();
                                    foreach (var err in erroresList)
                                    {
                                        respuesta.errores.Add(err.ToString());
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                log4.Warn($"Error al procesar lista de errores de cancelación: {ex.Message}");
                            }
                        }
                        
                        if (respuesta.errores.Count == 0)
                        {
                            log4.Info($"Factura {idFactura} cancelada exitosamente en TuFacturaApp. CAE Cancelación: {respuesta.cae}");
                        }
                        else
                        {
                            log4.Error($"Errores en cancelación de TuFacturaApp: {string.Join(", ", respuesta.errores)}");
                        }
                    }
                }
                else
                {
                    string errorMsg = $"Error en cancelación de TuFacturaApp. Status: {response?.StatusCode}, Content: {response?.Content}";
                    log4.Error(errorMsg);
                    
                    if (response != null && !string.IsNullOrEmpty(response.Content))
                    {
                        log4.Error($"Contenido de error: {response.Content}");
                    }
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al cancelar factura {idFactura} en TuFacturaApp: {ex.Message}", ex);
                respuesta.errores.Add($"Error interno: {ex.Message}");
            }
            
            TimeSpan duracion = DateTime.Now - fechaInicio;
            log4.Info($"Cancelación de factura {idFactura} en TuFacturaApp finalizada. Duración: {duracion.TotalSeconds:F2} segundos. Errores: {respuesta.errores.Count}");
            
            return respuesta;
        }

        /// <summary>
        /// Consulta el estado de una factura en TuFacturaApp
        /// </summary>
        /// <param name="idFactura">ID de la factura a consultar</param>
        /// <returns>FacturaResponse con el estado actual</returns>
        public FacturaResponse ConsultarEstado(int idFactura)
        {
            FacturaResponse respuesta = new FacturaResponse { errores = new List<string>() };
            
            try
            {
                log4.Info($"Consultando estado de factura {idFactura} en TuFacturaApp");
                
                var cliente = new RestClient("https://api.tufacturaapp.com/");
                var request = new RestRequest($"facturas/{idFactura}", Method.GET);
                
                // Agregar headers de autenticación
                request.AddHeader("x-api-key", API_KEY);
                request.AddHeader("x-api-token", API_TOKEN);
                request.AddHeader("x-user-token", USER_TOKEN);
                request.AddHeader("x-webhook-token", WEBHOOK_TOKEN);
                
                var response = cliente.Execute(request);
                if (response != null && response.IsSuccessful)
                {
                    log4.Debug($"Estado obtenido de TuFacturaApp: {response.Content}");
                    
                    var data = SimpleJson.DeserializeObject<Dictionary<string, object>>(response.Content);
                    if (data != null)
                    {
                        respuesta.estado = data.ContainsKey("estado") ? data["estado"]?.ToString() : null;
                        respuesta.mensaje = data.ContainsKey("mensaje") ? data["mensaje"]?.ToString() : null;
                        
                        log4.Info($"Estado de factura {idFactura}: {respuesta.estado}");
                    }
                }
                else
                {
                    string errorMsg = $"Error al consultar estado. Status: {response?.StatusCode}";
                    log4.Error(errorMsg);
                    respuesta.errores.Add(errorMsg);
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Excepción al obtener estado de factura {idFactura}: {ex.Message}", ex);
                respuesta.errores.Add($"Error interno: {ex.Message}");
            }
            
            return respuesta;
        }

        /// <summary>
        /// Sincroniza el estado de una factura con TuFacturaApp
        /// </summary>
        /// <param name="factura">Factura a sincronizar</param>
        /// <returns>true si la sincronización fue exitosa</returns>
        public bool SincronizarEstado(Facturas factura)
        {
            try
            {
                log4.Info($"Sincronizando estado de factura {factura.Id} con TuFacturaApp");
                
                var estadoResponse = this.ConsultarEstado(factura.Id);
                if (estadoResponse.errores.Count == 0 && !string.IsNullOrEmpty(estadoResponse.estado))
                {
                    factura.EstadoTuFacturaApp = estadoResponse.estado;
                    factura.FechaSincronizacionTuFacturaApp = DateTime.Now;
                    factura.SincronizadoTuFacturaApp = true;
                    factura.ErrorTuFacturaApp = null;
                    
                    log4.Info($"Factura {factura.Id} sincronizada exitosamente. Estado: {estadoResponse.estado}");
                    return true;
                }
                else
                {
                    factura.ErrorTuFacturaApp = string.Join(", ", estadoResponse.errores);
                    factura.IntentosSincronizacion++;
                    
                    log4.Error($"Error al sincronizar factura {factura.Id}: {factura.ErrorTuFacturaApp}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                factura.ErrorTuFacturaApp = ex.Message;
                factura.IntentosSincronizacion++;
                
                log4.Error($"Excepción al sincronizar factura {factura.Id}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Arma el comprobante para enviar a TuFacturaApp
        /// </summary>
        private Dictionary<string, object> ArmarComprobante(FacturaDTO datos)
        {
            try
            {
                var comprobante = new Dictionary<string, object>
                {
                    ["tipo_comprobante"] = "FACTURA_A",
                    ["fecha"] = datos.fecha.ToString("yyyy-MM-dd"),
                    ["cliente"] = new Dictionary<string, object>
                    {
                        ["tipo_documento"] = "CUIT",
                        ["numero_documento"] = "20123456789", // Obtener del cliente
                        ["razon_social"] = "Cliente Ejemplo", // Obtener del cliente
                        ["domicilio"] = "Dirección del cliente" // Obtener del cliente
                    },
                    ["items"] = datos.detalle.Select(d => new Dictionary<string, object>
                    {
                        ["descripcion"] = "Producto", // Obtener del producto
                        ["cantidad"] = d.cantidad,
                        ["precio_unitario"] = d.precioUnitario,
                        ["alicuota_iva"] = 21.0
                    }).ToList(),
                    ["subtotal"] = datos.total,
                    ["iva"] = datos.total * 0.21m,
                    ["total"] = datos.total * 1.21m
                };
                
                return comprobante;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar comprobante: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Arma el detalle de la factura
        /// </summary>
        private List<Dictionary<string, object>> ArmarDetalle(List<FacturaDetalleDTO> detalles)
        {
            try
            {
                var items = new List<Dictionary<string, object>>();
                
                foreach (var detalle in detalles)
                {
                    var item = new Dictionary<string, object>
                    {
                        ["descripcion"] = "Producto", // Obtener del producto
                        ["cantidad"] = detalle.cantidad,
                        ["precio_unitario"] = detalle.precioUnitario,
                        ["alicuota_iva"] = 21.0
                    };
                    
                    items.Add(item);
                }
                
                return items;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar detalle: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Arma los datos para cancelar una factura
        /// </summary>
        private Dictionary<string, object> ArmarDatosCancelacion(int idFactura, string motivoCancelacion)
        {
            try
            {
                // Obtener la factura de la base de datos
                var facturaRepositorio = new Data.Repositorio.FacturasRepositorio();
                var factura = facturaRepositorio.Obtener(idFactura);
                
                if (factura == null)
                {
                    log4.Error($"No se encontró la factura {idFactura} para cancelar");
                    throw new InvalidOperationException($"Factura {idFactura} no encontrada");
                }
                
                // Obtener el tipo de comprobante
                var tiposFacturaRepositorio = new Data.Repositorio.TiposFacturaRepositorio();
                var tipoComprobante = tiposFacturaRepositorio.Obtener(factura.idTipoComprobante);
                
                var datosCancelacion = new Dictionary<string, object>
                {
                    ["motivo_cancelacion"] = motivoCancelacion,
                    ["tipo_comprobante"] = tipoComprobante?.prefijo ?? "FACTURA_A",
                    ["cae"] = factura.CAE,
                    ["fecha"] = factura.fecha.ToString("yyyy-MM-dd")
                };
                
                log4.Debug($"Datos de cancelación preparados para factura {idFactura}: CAE={factura.CAE}, Tipo={tipoComprobante?.prefijo}");
                
                return datosCancelacion;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar datos de cancelación para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
        }
    }
}
