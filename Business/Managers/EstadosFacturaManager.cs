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
    public class EstadosFacturaManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(EstadosFacturaManager));
        private readonly EstadosFacturaRepositorio repositorio;
        
        public EstadosFacturaManager()
        {
            repositorio = new EstadosFacturaRepositorio();
        }
        
        public List<EstadosFactura> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los estados de factura");
                var estadosFactura = repositorio.ObtenerTodos();
                log4.Info($"Estados de factura obtenidos: {estadosFactura.Count}");
                return estadosFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los estados de factura: {ex.Message}", ex);
                return new List<EstadosFactura>();
            }
        }
        
        public EstadosFactura Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo estado de factura con ID: {id}");
                var estadoFactura = repositorio.Obtener(id);
                if (estadoFactura != null)
                {
                    log4.Info($"Estado de factura encontrado: {estadoFactura.nombre}");
                }
                else
                {
                    log4.Warn($"Estado de factura con ID {id} no encontrado");
                }
                return estadoFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener estado de factura {id}: {ex.Message}", ex);
                return null;
            }
        }
        
        public EstadosFactura ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo estado de factura por nombre: {nombre}");
                var estadoFactura = repositorio.ObtenerPorNombre(nombre);
                if (estadoFactura != null)
                {
                    log4.Info($"Estado de factura encontrado por nombre: {estadoFactura.nombre}");
                }
                else
                {
                    log4.Warn($"Estado de factura con nombre {nombre} no encontrado");
                }
                return estadoFactura;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener estado de factura por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(EstadosFactura datos)
        {
            try
            {
                log4.Info($"Insertando nuevo estado de factura: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del estado de factura no puede estar vacío");
                    return false;
                }

                // Validar que el nombre no exista
                var estadoFacturaExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (estadoFacturaExistente != null)
                {
                    log4.Warn($"Estado de factura con nombre {datos.nombre} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Estado de factura insertado exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar estado de factura: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(EstadosFactura datos)
        {
            try
            {
                log4.Info($"Editando estado de factura: {datos.Id}");
                
                var estadoFacturaExistente = repositorio.Obtener(datos.Id);
                if (estadoFacturaExistente == null)
                {
                    log4.Error($"Estado de factura no encontrado: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del estado de factura no puede estar vacío");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otro estado de factura
                var estadoFacturaConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (estadoFacturaConNombre != null && estadoFacturaConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otro estado de factura");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Estado de factura actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar estado de factura: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado del estado de factura {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del estado de factura {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del estado de factura {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del estado de factura {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del estado de factura {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del estado de factura {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
