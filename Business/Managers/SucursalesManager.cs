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
    public class SucursalesManager
    {
        private readonly SucursalesRepositorio repositorio;
        private static readonly ILog log4 = LogManager.GetLogger(typeof(SucursalesManager));
        
        public SucursalesManager()
        {
            repositorio = new SucursalesRepositorio();
        }

        /// <summary>
        /// Obtiene todas las sucursales activas
        /// </summary>
        /// <returns>Lista de sucursales</returns>
        public List<Sucursales> ObtenerTodas()
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                log4.Info("Obteniendo todas las sucursales");
                respuesta = repositorio.ObtenerTodos();
                log4.Info($"Se obtuvieron {respuesta.Count} sucursales exitosamente");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursales: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene una sucursal por su ID
        /// </summary>
        /// <param name="id">ID de la sucursal</param>
        /// <returns>Sucursal encontrada</returns>
        public Sucursales Obtener(int id)
        {
            Sucursales respuesta = null;
            try
            {
                log4.Info($"Obteniendo sucursal con ID: {id}");
                respuesta = repositorio.Obtener(id);
                if (respuesta != null)
                {
                    log4.Info($"Sucursal {id} obtenida exitosamente");
                }
                else
                {
                    log4.Warn($"No se encontró la sucursal con ID: {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursal {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene sucursales activas
        /// </summary>
        /// <returns>Lista de sucursales activas</returns>
        public List<Sucursales> ObtenerActivas()
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                log4.Info("Obteniendo sucursales activas");
                respuesta = repositorio.ObtenerActivas();
                log4.Info($"Se obtuvieron {respuesta.Count} sucursales activas");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursales activas: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene sucursales por tipo de producto
        /// </summary>
        /// <param name="tipoProducto">Tipo de producto (PINO, MELAMINA)</param>
        /// <returns>Lista de sucursales del tipo especificado</returns>
        public List<Sucursales> ObtenerPorTipoProducto(string tipoProducto)
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                log4.Info($"Obteniendo sucursales para tipo de producto: {tipoProducto}");
                respuesta = repositorio.ObtenerPorTipoProducto(tipoProducto);
                log4.Info($"Se obtuvieron {respuesta.Count} sucursales para {tipoProducto}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursales por tipo de producto {tipoProducto}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene una sucursal por nombre
        /// </summary>
        /// <param name="nombre">Nombre de la sucursal</param>
        /// <returns>Sucursal encontrada</returns>
        public Sucursales ObtenerPorNombre(string nombre)
        {
            Sucursales respuesta = null;
            try
            {
                log4.Info($"Obteniendo sucursal por nombre: {nombre}");
                respuesta = repositorio.ObtenerPorNombre(nombre);
                if (respuesta != null)
                {
                    log4.Info($"Sucursal '{nombre}' obtenida exitosamente");
                }
                else
                {
                    log4.Warn($"No se encontró la sucursal con nombre: {nombre}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursal por nombre '{nombre}': {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Inserta una nueva sucursal
        /// </summary>
        /// <param name="datos">Datos de la sucursal</param>
        /// <returns>ID de la sucursal insertada</returns>
        public int Insertar(Sucursales datos)
        {
            int respuesta = 0;
            try
            {
                log4.Info($"Insertando nueva sucursal: {datos.nombre}");
                
                // Validar datos
                if (string.IsNullOrEmpty(datos.nombre))
                {
                    log4.Error("El nombre de la sucursal no puede estar vacío");
                    return 0;
                }

                // Verificar que no exista una sucursal con el mismo nombre
                var existente = repositorio.ObtenerPorNombre(datos.nombre);
                if (existente != null)
                {
                    log4.Warn($"Ya existe una sucursal con el nombre: {datos.nombre}");
                    return 0;
                }

                // Configurar campos de auditoría
                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                datos.IsDeleted = false;

                respuesta = repositorio.Insertar(datos);
                if (respuesta > 0)
                {
                    log4.Info($"Sucursal '{datos.nombre}' insertada exitosamente con ID: {respuesta}");
                }
                else
                {
                    log4.Error("No se pudo insertar la sucursal");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar sucursal: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Actualiza una sucursal existente
        /// </summary>
        /// <param name="datos">Datos actualizados de la sucursal</param>
        /// <returns>True si se actualizó correctamente</returns>
        public bool Actualizar(Sucursales datos)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Actualizando sucursal con ID: {datos.Id}");
                
                // Validar que la sucursal exista
                var existente = repositorio.Obtener(datos.Id);
                if (existente == null)
                {
                    log4.Error($"No se encontró la sucursal con ID: {datos.Id}");
                    return false;
                }

                // Configurar campos de auditoría
                datos.fechaLog = DateTime.Now;

                respuesta = repositorio.Actualizar(datos);
                if (respuesta)
                {
                    log4.Info($"Sucursal {datos.Id} actualizada exitosamente");
                }
                else
                {
                    log4.Error($"No se pudo actualizar la sucursal {datos.Id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar sucursal {datos.Id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Actualiza el estado activo de una sucursal
        /// </summary>
        /// <param name="id">ID de la sucursal</param>
        /// <param name="activa">Estado activo</param>
        /// <param name="userLog">Usuario que realiza el cambio</param>
        /// <returns>True si se actualizó correctamente</returns>
        public bool ActualizarEstado(int id, bool activa, string userLog)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Actualizando estado de sucursal {id} a {(activa ? "ACTIVA" : "INACTIVA")}. Usuario: {userLog}");
                
                respuesta = repositorio.ActualizarEstado(id, activa, userLog, DateTime.Now);
                if (respuesta)
                {
                    log4.Info($"Estado de sucursal {id} actualizado exitosamente a {(activa ? "ACTIVA" : "INACTIVA")}");
                }
                else
                {
                    log4.Error($"No se pudo actualizar el estado de la sucursal {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de sucursal {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Actualiza el estado de eliminación de una sucursal
        /// </summary>
        /// <param name="id">ID de la sucursal</param>
        /// <param name="isdelete">Estado de eliminación</param>
        /// <param name="userLog">Usuario que realiza el cambio</param>
        /// <returns>True si se actualizó correctamente</returns>
        public bool ActualizarEstadoEliminacion(int id, bool isdelete, string userLog)
        {
            bool respuesta = false;
            try
            {
                log4.Info($"Actualizando estado de eliminación de sucursal {id} a {(isdelete ? "ELIMINADA" : "ACTIVA")}. Usuario: {userLog}");
                
                respuesta = repositorio.ActualizarEstadoEliminacion(id, isdelete, userLog, DateTime.Now);
                if (respuesta)
                {
                    log4.Info($"Estado de eliminación de sucursal {id} actualizado exitosamente a {(isdelete ? "ELIMINADA" : "ACTIVA")}");
                }
                else
                {
                    log4.Error($"No se pudo actualizar el estado de eliminación de la sucursal {id}");
                }
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de eliminación de sucursal {id}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }

        /// <summary>
        /// Obtiene las sucursales disponibles para un usuario según su perfil
        /// </summary>
        /// <param name="idPerfil">ID del perfil del usuario</param>
        /// <returns>Lista de sucursales disponibles</returns>
        public List<Sucursales> ObtenerPorPerfilUsuario(int idPerfil)
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                log4.Info($"Obteniendo sucursales para perfil de usuario: {idPerfil}");
                
                // Lógica para determinar sucursales según perfil
                switch (idPerfil)
                {
                    case 1: // ADMINISTRADOR - Todas las sucursales
                        respuesta = repositorio.ObtenerActivas();
                        break;
                    case 2: // VENDEDOR PINO - Solo sucursales de pino
                        respuesta = repositorio.ObtenerPorTipoProducto("PINO");
                        break;
                    case 3: // VENDEDOR MELAMINA - Solo sucursales de melamina
                        respuesta = repositorio.ObtenerPorTipoProducto("MELAMINA");
                        break;
                    default:
                        log4.Warn($"Perfil de usuario no reconocido: {idPerfil}");
                        break;
                }
                
                log4.Info($"Se obtuvieron {respuesta.Count} sucursales para el perfil {idPerfil}");
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener sucursales por perfil de usuario {idPerfil}: {ex.Message}", ex);
                throw;
            }
            return respuesta;
        }
    }
}
