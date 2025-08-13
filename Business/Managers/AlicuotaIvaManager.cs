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
    public class AlicuotaIvaManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(AlicuotaIvaManager));
        private readonly AlicuotaIvaRepositorio repositorio;
        
        public AlicuotaIvaManager()
        {
            repositorio = new AlicuotaIvaRepositorio();
        }
        
        public List<AlicuotaIva> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todas las alicuotas de IVA");
                var alicuotas = repositorio.ObtenerTodos();
                log4.Info($"Alicuotas de IVA obtenidas: {alicuotas.Count}");
                return alicuotas;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todas las alicuotas de IVA: {ex.Message}", ex);
                return new List<AlicuotaIva>();
            }
        }
        
        public AlicuotaIva Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo alicuota de IVA con ID: {id}");
                var alicuota = repositorio.Obtener(id);
                if (alicuota != null)
                {
                    log4.Info($"Alicuota de IVA encontrada: {alicuota.nombre} ({alicuota.porcentaje}%)");
                }
                else
                {
                    log4.Warn($"Alicuota de IVA con ID {id} no encontrada");
                }
                return alicuota;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener alicuota de IVA {id}: {ex.Message}", ex);
                return null;
            }
        }
        
        public AlicuotaIva ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo alicuota de IVA por nombre: {nombre}");
                var alicuota = repositorio.ObtenerPorNombre(nombre);
                if (alicuota != null)
                {
                    log4.Info($"Alicuota de IVA encontrada por nombre: {alicuota.nombre} ({alicuota.porcentaje}%)");
                }
                else
                {
                    log4.Warn($"Alicuota de IVA con nombre {nombre} no encontrada");
                }
                return alicuota;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener alicuota de IVA por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public AlicuotaIva ObtenerPorPorcentaje(decimal porcentaje)
        {
            try
            {
                log4.Info($"Obteniendo alicuota de IVA por porcentaje: {porcentaje}%");
                var alicuota = repositorio.ObtenerPorPorcentaje(porcentaje);
                if (alicuota != null)
                {
                    log4.Info($"Alicuota de IVA encontrada por porcentaje: {alicuota.nombre} ({alicuota.porcentaje}%)");
                }
                else
                {
                    log4.Warn($"Alicuota de IVA con porcentaje {porcentaje}% no encontrada");
                }
                return alicuota;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener alicuota de IVA por porcentaje {porcentaje}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(AlicuotaIva datos)
        {
            try
            {
                log4.Info($"Insertando nueva alicuota de IVA: {datos.nombre} ({datos.porcentaje}%)");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la alicuota de IVA no puede estar vacío");
                    return false;
                }

                // Validar que el porcentaje sea válido
                if (datos.porcentaje < 0 || datos.porcentaje > 100)
                {
                    log4.Warn($"El porcentaje de la alicuota de IVA debe estar entre 0 y 100. Valor recibido: {datos.porcentaje}");
                    return false;
                }

                // Validar que el nombre no exista
                var alicuotaExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (alicuotaExistente != null)
                {
                    log4.Warn($"Alicuota de IVA con nombre {datos.nombre} ya existe");
                    return false;
                }

                // Validar que el porcentaje no exista
                var alicuotaConPorcentaje = repositorio.ObtenerPorPorcentaje(datos.porcentaje);
                if (alicuotaConPorcentaje != null)
                {
                    log4.Warn($"Alicuota de IVA con porcentaje {datos.porcentaje}% ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                datos.activo = true;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Alicuota de IVA insertada exitosamente: {datos.nombre} ({datos.porcentaje}%)");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar alicuota de IVA: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(AlicuotaIva datos)
        {
            try
            {
                log4.Info($"Editando alicuota de IVA: {datos.Id}");
                
                var alicuotaExistente = repositorio.Obtener(datos.Id);
                if (alicuotaExistente == null)
                {
                    log4.Error($"Alicuota de IVA no encontrada: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la alicuota de IVA no puede estar vacío");
                    return false;
                }

                // Validar que el porcentaje sea válido
                if (datos.porcentaje < 0 || datos.porcentaje > 100)
                {
                    log4.Warn($"El porcentaje de la alicuota de IVA debe estar entre 0 y 100. Valor recibido: {datos.porcentaje}");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otra alicuota
                var alicuotaConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (alicuotaConNombre != null && alicuotaConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otra alicuota de IVA");
                    return false;
                }

                // Verificar que el porcentaje no esté en uso por otra alicuota
                var alicuotaConPorcentaje = repositorio.ObtenerPorPorcentaje(datos.porcentaje);
                if (alicuotaConPorcentaje != null && alicuotaConPorcentaje.Id != datos.Id)
                {
                    log4.Warn($"Porcentaje {datos.porcentaje}% ya existe en otra alicuota de IVA");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Alicuota de IVA actualizada exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar alicuota de IVA: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado de la alicuota de IVA {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la alicuota de IVA {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la alicuota de IVA {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado de la alicuota de IVA {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la alicuota de IVA {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la alicuota de IVA {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
