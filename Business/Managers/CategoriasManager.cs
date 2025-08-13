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
    public class CategoriasManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(CategoriasManager));
        private readonly CategoriaRepositorio repositorio;
        
        public CategoriasManager()
        {
            repositorio = new CategoriaRepositorio();
        }

        public List<Categoria> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todas las categorías");
                var categorias = repositorio.ObtenerTodos();
                log4.Info($"Categorías obtenidas: {categorias.Count}");
                return categorias;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todas las categorías: {ex.Message}", ex);
                return new List<Categoria>();
            }
        }
        
        public Categoria Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo categoría con ID: {id}");
                var categoria = repositorio.Obtener(id);
                if (categoria != null)
                {
                    log4.Info($"Categoría encontrada: {categoria.nombre}");
                }
                else
                {
                    log4.Warn($"Categoría con ID {id} no encontrada");
                }
                return categoria;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener categoría {id}: {ex.Message}", ex);
                return null;
            }
        }

        public bool Insertar(Categoria datos)
        {
            try
            {
                log4.Info($"Insertando nueva categoría: {datos.nombre}");
                
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la categoría no puede estar vacío");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado)
                {
                    log4.Info($"Categoría insertada exitosamente: {datos.nombre}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar categoría: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(Categoria datos)
        {
            try
            {
                log4.Info($"Editando categoría: {datos.Id}");
                
                var categoriaExistente = repositorio.Obtener(datos.Id);
                if (categoriaExistente == null)
                {
                    log4.Error($"Categoría no encontrada: {datos.Id}");
                    return false;
                }

                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(datos.nombre))
                {
                    log4.Warn("El nombre de la categoría no puede estar vacío");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Editar(datos);
                
                if (resultado)
                {
                    log4.Info($"Categoría actualizada exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar categoría: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(ActualizarEstados datos)
        {
            try
            {
                log4.Info($"Actualizando estado de la categoría {datos.id} a IsDeleted: {datos.isdelete}");
                
                var resultado = repositorio.ActualizarEstado(datos.id, datos.isdelete, datos.log.userLog, (DateTime)datos.log.fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la categoría {datos.id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la categoría {datos.id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado de la categoría {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado de la categoría {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado de la categoría {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
