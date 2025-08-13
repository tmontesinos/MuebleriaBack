using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Entidades;
using Data.Repositorio;
using Entities.Entidades;
using log4net;

namespace Business.Managers
{
    public class FacturaTributoManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(FacturaTributoManager));
        private readonly FacturaTributoRepositorio repositorio;
        
        public FacturaTributoManager() {
            repositorio = new FacturaTributoRepositorio();
        }

        public FacturaTributoDTO ObtenerTributoDTO(int idFactura)
        {
            FacturaTributoDTO respuesta = null;
            try
            {
                log4.Info($"Obteniendo tributo DTO para factura: {idFactura}");
                var generado = this.ObtenerPorFactura(idFactura);
                if (generado != null) {
                    respuesta = new FacturaTributoDTO {
                        regimen       = generado.regimen,
                        baseImponible = generado.baseImponible,
                        alicuota      = generado.alicuota,
                        total         = generado.total,
                        descripcion   = generado.descripcion
                    };
                    log4.Info($"Tributo DTO obtenido exitosamente para factura: {idFactura}");
                }
                else
                {
                    log4.Warn($"No se encontró tributo para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener tributo DTO para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        public FacturaTributo ObtenerPorFactura(int idFactura)
        {
            FacturaTributo respuesta = null;
            try
            {
                log4.Info($"Obteniendo tributo para factura: {idFactura}");
                var generado = repositorio.ObtenerPorFactura(idFactura);
                if (generado != null)
                {
                    respuesta = generado;
                    log4.Info($"Tributo encontrado para factura: {idFactura}");
                }
                else
                {
                    log4.Warn($"No se encontró tributo para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener tributo para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        public bool Insertar(int idFactura,FacturaTributoDTO datos,Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Insertando tributo para factura: {idFactura}");
                var tributo = this.ArmarNuevoTributo(idFactura, datos, log);
                if(tributo != null)
                {
                    respuesta = repositorio.Insertar(tributo);
                    if (respuesta)
                    {
                        log4.Info($"Tributo insertado exitosamente para factura: {idFactura}");
                    }
                    else
                    {
                        log4.Error($"Error al insertar tributo para factura: {idFactura}");
                    }
                }
                else
                {
                    log4.Error($"No se pudo armar tributo para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar tributo para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        public bool Cancelar(int idFactura, Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Cancelando tributo para factura: {idFactura}");
                var tributo = this.ObtenerPorFactura(idFactura);
                if (tributo != null) {
                    respuesta = repositorio.ActualizarEstado(tributo.Id, true, log?.userLog ?? "Sistema", log?.fechaLog ?? DateTime.Now);
                    if (respuesta)
                    {
                        log4.Info($"Tributo cancelado exitosamente para factura: {idFactura}");
                    }
                    else
                    {
                        log4.Error($"Error al cancelar tributo para factura: {idFactura}");
                    }
                }
                else
                {
                    log4.Warn($"No se encontró tributo para cancelar en factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al cancelar tributo para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        //AUXILIAR
        public FacturaTributo ArmarNuevoTributo(int idFactura, FacturaTributoDTO datos, Logs log)
        {
            FacturaTributo respuesta = null;
            try
            {
                log4.Info($"Armando nuevo tributo para factura: {idFactura}");
                respuesta = new FacturaTributo
                {
                    idFactura     = idFactura,
                    regimen       = datos.regimen,
                    baseImponible = datos.baseImponible,
                    alicuota      = datos.alicuota,
                    total         = datos.total,
                    descripcion   = datos.descripcion,
                    userLog       = log?.userLog ?? "Sistema",
                    fechaLog      = log?.fechaLog ?? DateTime.Now
                };
                log4.Info($"Tributo armado exitosamente para factura: {idFactura}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar tributo para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
    }
}
