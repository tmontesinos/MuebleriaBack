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
    public class PerfilesManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(PerfilesManager));
        private readonly PerfilesRepositorio repositorio;
        
        public PerfilesManager()
        {
            repositorio = new PerfilesRepositorio();
        }
        
        public List<Perfiles> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los perfiles");
                var perfiles = repositorio.ObtenerTodos();
                log4.Info($"Perfiles obtenidos: {perfiles.Count}");
                return perfiles;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los perfiles: {ex.Message}", ex);
                return new List<Perfiles>();
            }
        }
        
        public Perfiles Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo perfil con ID: {id}");
                var perfil = repositorio.Obtener(id);
                if (perfil != null)
                {
                    log4.Info($"Perfil encontrado: {perfil.nombre}");
                }
                else
                {
                    log4.Warn($"Perfil con ID {id} no encontrado");
                }
                return perfil;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener perfil {id}: {ex.Message}", ex);
                return null;
            }
        }

        public Perfiles ObtenerPorNombre(string nombre)
        {
            try
            {
                log4.Info($"Obteniendo perfil por nombre: {nombre}");
                var perfil = repositorio.ObtenerPorNombre(nombre);
                if (perfil != null)
                {
                    log4.Info($"Perfil encontrado por nombre: {perfil.nombre}");
                }
                else
                {
                    log4.Warn($"Perfil con nombre {nombre} no encontrado");
                }
                return perfil;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener perfil por nombre {nombre}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(Perfiles datos)
        {
            try
            {
                log4.Info($"Insertando nuevo perfil: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del perfil no puede estar vacío");
                    return false;
                }

                // Validar que el nombre no exista
                var perfilExistente = repositorio.ObtenerPorNombre(datos.nombre);
                if (perfilExistente != null)
                {
                    log4.Warn($"Perfil con nombre {datos.nombre} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Perfil insertado exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar perfil: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(Perfiles datos)
        {
            try
            {
                log4.Info($"Editando perfil: {datos.Id}");
                
                var perfilExistente = repositorio.Obtener(datos.Id);
                if (perfilExistente == null)
                {
                    log4.Error($"Perfil no encontrado: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre del perfil no puede estar vacío");
                    return false;
                }

                // Verificar que el nombre no esté en uso por otro perfil
                var perfilConNombre = repositorio.ObtenerPorNombre(datos.nombre);
                if (perfilConNombre != null && perfilConNombre.Id != datos.Id)
                {
                    log4.Warn($"Nombre {datos.nombre} ya existe en otro perfil");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Perfil actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar perfil: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado del perfil {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del perfil {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del perfil {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del perfil {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del perfil {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del perfil {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
