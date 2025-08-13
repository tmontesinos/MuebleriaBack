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
    public class MediosPagoManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(MediosPagoManager));
        private readonly MediosPagoRepositorio repositorio;

        public MediosPagoManager()
        {
            repositorio = new MediosPagoRepositorio();
        }

        public List<MediosPagos> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los medios de pago");
                var mediosPago = repositorio.ObtenerTodos();
                log4.Info($"Medios de pago obtenidos: {mediosPago.Count}");
                return mediosPago;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los medios de pago: {ex.Message}", ex);
                return new List<MediosPagos>();
            }
        }
        
        public MediosPagos Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo medio de pago con ID: {id}");
                var medioPago = repositorio.Obtener(id);
                if (medioPago != null)
                {
                    log4.Info($"Medio de pago encontrado: {medioPago.nombre}");
                }
                else
                {
                    log4.Warn($"Medio de pago con ID {id} no encontrado");
                }
                return medioPago;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener medio de pago {id}: {ex.Message}", ex);
                return null;
            }
        }

        public MediosPagos ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo medio de pago por nombre: {nombre}");
                var medioPago = repositorio.ObtenerPorNombre(nombre);
                if (medioPago != null)
                {
                    log4.Info($"Medio de pago encontrado por nombre: {medioPago.nombre}");
                }
                else
                {
                    log4.Warn($"Medio de pago con nombre {nombre} no encontrado");
                }
                return medioPago;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener medio de pago por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(MediosPagos datos)
        {
            try
            {
                log4.Info($"Insertando nuevo medio de pago: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del medio de pago no puede estar vacío");
                    return false;
                }

                // Validar que el nombre no exista
                var medioPagoExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (medioPagoExistente != null)
                {
                    log4.Warn($"Medio de pago con nombre {datos.nombre} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Medio de pago insertado exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar medio de pago: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(MediosPagos datos)
        {
            try
            {
                log4.Info($"Editando medio de pago: {datos.Id}");
                
                var medioPagoExistente = repositorio.Obtener(datos.Id);
                if (medioPagoExistente == null)
                {
                    log4.Error($"Medio de pago no encontrado: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del medio de pago no puede estar vacío");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otro medio de pago
                var medioPagoConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (medioPagoConNombre != null && medioPagoConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otro medio de pago");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Medio de pago actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar medio de pago: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado del medio de pago {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del medio de pago {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del medio de pago {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del medio de pago {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del medio de pago {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del medio de pago {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
