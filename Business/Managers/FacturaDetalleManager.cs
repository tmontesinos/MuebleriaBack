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
    public class FacturaDetalleManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(FacturaDetalleManager));
        private readonly FacturaDetalleRepositorio repositorio;
        
        public FacturaDetalleManager()
        {
            repositorio = new FacturaDetalleRepositorio();
        }
        
        public List<FacturaDetalleDTO> ObtenerDetalleDTO(int idFactura)
        {
            List<FacturaDetalleDTO> respuesta = new List<FacturaDetalleDTO>();
            try
            {
                log4.Info($"Obteniendo detalle DTO para factura: {idFactura}");
                var detalles = this.ObtenerPorFactura(idFactura);
                foreach (var item in detalles)
                {
                    respuesta.Add(new FacturaDetalleDTO
                    {
                        idUnidadMedida = item.idUnidadMedida,
                        idProducto = item.idProducto,
                        idIva = item.idIva,
                        cantidad = item.cantidad,
                        listaPrecios =item.listaPrecios,
                        rg5329 = item.rg5329,
                        leyenda = item.leyenda,
                        precioUnitario = item.precioUnitario,
                        bonificacion = item.bonificacion,
                        Subtotal = item.Subtotal,
                        AlicuotaIva = item.AlicuotaIva
                    });
                }
                log4.Info($"Detalle DTO obtenido exitosamente para factura: {idFactura}. Cantidad de items: {respuesta.Count}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener detalle DTO para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        public List<FacturaDetalle> ObtenerPorFactura(int idFactura)
        {
            List<FacturaDetalle> respuesta = new List<FacturaDetalle>();
            try
            {
                log4.Info($"Obteniendo detalles para factura: {idFactura}");
                var generados = repositorio.ObtenerPorFactura(idFactura);
                if (generados.Count() > 0) {
                    respuesta = generados;
                    log4.Info($"Detalles obtenidos exitosamente para factura: {idFactura}. Cantidad: {respuesta.Count}");
                }
                else
                {
                    log4.Warn($"No se encontraron detalles para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener detalles para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        public bool Insertar(int idFactura, List<FacturaDetalleDTO> datos, Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Insertando detalles para factura: {idFactura}. Cantidad de items: {datos?.Count ?? 0}");
                var detalles = this.ArmarNuevoDetalle(idFactura, datos, log);
                foreach (var item in detalles)
                {
                    respuesta = repositorio.Insertar(item);
                    if (!respuesta)
                    {
                        log4.Error($"Error al insertar detalle para factura: {idFactura}");
                        break;
                    }
                }
                if (respuesta)
                {
                    log4.Info($"Detalles insertados exitosamente para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar detalles para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        public bool Cancelar(int idFactura,Logs log)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Cancelando detalles para factura: {idFactura}");
                var detalles = this.ObtenerPorFactura(idFactura);
                foreach (var item in detalles)
                {
                    respuesta = repositorio.ActualizarEstado(item.Id, true, log?.userLog ?? "Sistema", log?.fechaLog ?? DateTime.Now);
                    if (!respuesta)
                    {
                        log4.Error($"Error al cancelar detalle {item.Id} para factura: {idFactura}");
                        break;
                    }
                }
                if (respuesta)
                {
                    log4.Info($"Detalles cancelados exitosamente para factura: {idFactura}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al cancelar detalles para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
        
        //AUXILIARES 
        public List<FacturaDetalle> ArmarNuevoDetalle(int idFactura, List<FacturaDetalleDTO> datos,Logs log)
        {
            List<FacturaDetalle> respuesta = new List<FacturaDetalle>();
            try
            {
                log4.Info($"Armando nuevo detalle para factura: {idFactura}. Cantidad de items: {datos?.Count ?? 0}");
                foreach (var item in datos)
                {
                    var nuevo = new FacturaDetalle
                    {
                        idFactura = idFactura,
                        idUnidadMedida = item.idUnidadMedida,
                        idProducto = item.idProducto,
                        idIva = item.idIva,
                        cantidad = item.cantidad,
                        listaPrecios = item.listaPrecios,
                        rg5329 = item.rg5329,
                        leyenda = item.leyenda,
                        precioUnitario = item.precioUnitario,
                        bonificacion = item.bonificacion,
                        Subtotal = item.Subtotal,
                        AlicuotaIva = item.AlicuotaIva,
                        userLog = log?.userLog ?? "Sistema",
                        fechaLog = log?.fechaLog ?? DateTime.Now
                    };
                    respuesta.Add(nuevo);
                }
                log4.Info($"Detalle armado exitosamente para factura: {idFactura}. Cantidad de items: {respuesta.Count}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al armar detalle para factura {idFactura}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
    }
}
