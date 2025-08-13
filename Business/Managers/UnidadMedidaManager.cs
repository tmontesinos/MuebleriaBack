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
    public class UnidadMedidaManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(UnidadMedidaManager));
        private readonly UnidadMedidaRepostorio repositorio;
        
        public UnidadMedidaManager()
        {
            repositorio = new UnidadMedidaRepostorio();
        }
        
        public List<UnidadMedida> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todas las unidades de medida");
                var unidadesMedida = repositorio.ObtenerTodos();
                log4.Info($"Unidades de medida obtenidas: {unidadesMedida.Count}");
                return unidadesMedida;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todas las unidades de medida: {ex.Message}", ex);
                return new List<UnidadMedida>();
            }
        }
        
        public UnidadMedida Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo unidad de medida con ID: {id}");
                var unidadMedida = repositorio.Obtener(id);
                if (unidadMedida != null)
                {
                    log4.Info($"Unidad de medida encontrada: {unidadMedida.nombre}");
                }
                else
                {
                    log4.Warn($"Unidad de medida con ID {id} no encontrada");
                }
                return unidadMedida;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener unidad de medida {id}: {ex.Message}", ex);
                return null;
            }
        }

        public UnidadMedida ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo unidad de medida por nombre: {nombre}");
                var unidadMedida = repositorio.ObtenerPorNombre(nombre);
                if (unidadMedida != null)
                {
                    log4.Info($"Unidad de medida encontrada por nombre: {unidadMedida.nombre}");
                }
                else
                {
                    log4.Warn($"Unidad de medida con nombre {nombre} no encontrada");
                }
                return unidadMedida;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener unidad de medida por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(UnidadMedida datos)
        {
            try
            {
                log4.Info($"Insertando nueva unidad de medida: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la unidad de medida no puede estar vacío");
                    return false;
                }

                // Validar que el nombre no exista
                var unidadMedidaExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (unidadMedidaExistente != null)
                {
                    log4.Warn($"Unidad de medida con nombre {datos.nombre} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Unidad de medida insertada exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar unidad de medida: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(UnidadMedida datos)
        {
            try
            {
                log4.Info($"Editando unidad de medida: {datos.Id}");
                
                var unidadMedidaExistente = repositorio.Obtener(datos.Id);
                if (unidadMedidaExistente == null)
                {
                    log4.Error($"Unidad de medida no encontrada: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la unidad de medida no puede estar vacío");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otra unidad de medida
                var unidadMedidaConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (unidadMedidaConNombre != null && unidadMedidaConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otra unidad de medida");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Unidad de medida actualizada exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar unidad de medida: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado de la unidad de medida {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la unidad de medida {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la unidad de medida {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado de la unidad de medida {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la unidad de medida {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la unidad de medida {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
