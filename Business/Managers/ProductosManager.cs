using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;
using Data.Repositorio;
using log4net;

namespace Business.Managers
{
    public class ProductosManager
    {
        private static readonly ILog log4 = LogManager.GetLogger(typeof(ProductosManager));
        private readonly ProductosRepositorio repositorio;

        public ProductosManager()
        {
            repositorio = new ProductosRepositorio();
        }

        public List<Productos> ObtenerTodos()
        {
            try
            {
                log4.Info("Obteniendo todos los productos");
                var productos = repositorio.ObtenerTodos();
                log4.Info($"Productos obtenidos: {productos.Count}");
                return productos;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener todos los productos: {ex.Message}", ex);
                return new List<Productos>();
            }
        }

        public Productos Obtener(int id)
        {
            try
            {
                log4.Info($"Obteniendo producto con ID: {id}");
                var producto = repositorio.Obtener(id);
                if (producto != null)
                {
                    log4.Info($"Producto encontrado: {producto.nombre}");
                }
                else
                {
                    log4.Warn($"Producto con ID {id} no encontrado");
                }
                return producto;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener producto {id}: {ex.Message}", ex);
                return null;
            }
        }

        public Productos ObtenerPorCodigo(string codigo)
        {
            try
            {
                log4.Info($"Obteniendo producto con código: {codigo}");
                var producto = repositorio.ObtenerPorCodigo(codigo);
                if (producto != null)
                {
                    log4.Info($"Producto encontrado: {producto.nombre}");
                }
                else
                {
                    log4.Warn($"Producto con código {codigo} no encontrado");
                }
                return producto;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener producto por código {codigo}: {ex.Message}", ex);
                return null;
            }
        }

        public List<Productos> ObtenerPorCategoria(int idCategoria)
        {
            try
            {
                log4.Info($"Obteniendo productos por categoría: {idCategoria}");
                var productos = repositorio.ObtenerPorCategoria(idCategoria);
                log4.Info($"Productos encontrados en categoría {idCategoria}: {productos.Count}");
                return productos;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener productos por categoría {idCategoria}: {ex.Message}", ex);
                return new List<Productos>();
            }
        }

        public List<Productos> ObtenerConStockBajo(int stockMinimo = 10)
        {
            try
            {
                log4.Info($"Obteniendo productos con stock bajo (mínimo: {stockMinimo})");
                var productos = repositorio.ObtenerConStockBajo(stockMinimo);
                log4.Info($"Productos con stock bajo encontrados: {productos.Count}");
                return productos;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al obtener productos con stock bajo: {ex.Message}", ex);
                return new List<Productos>();
            }
        }

        public bool Insertar(Productos datos)
        {
            try
            {
                log4.Info($"Insertando nuevo producto: {datos.nombre}");
                
                // Validar que el código no exista
                var productoExistente = repositorio.ObtenerPorCodigo(datos.codigo);
                if (productoExistente != null)
                {
                    log4.Warn($"Producto con código {datos.codigo} ya existe");
                    return false;
                }

                datos.fechaCreacion = DateTime.Now;
                datos.fechaLog = DateTime.Now;
                
                var resultado = repositorio.Insertar(datos);
                if (resultado > 0)
                {
                    log4.Info($"Producto insertado exitosamente. ID: {resultado}");
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al insertar producto: {ex.Message}", ex);
                return false;
            }
        }

        public bool Editar(Productos datos)
        {
            try
            {
                log4.Info($"Editando producto: {datos.Id}");
                
                var productoExistente = repositorio.Obtener(datos.Id);
                if (productoExistente == null)
                {
                    log4.Error($"Producto no encontrado: {datos.Id}");
                    return false;
                }

                // Verificar que el código no esté en uso por otro producto
                var productoConCodigo = repositorio.ObtenerPorCodigo(datos.codigo);
                if (productoConCodigo != null && productoConCodigo.Id != datos.Id)
                {
                    log4.Warn($"Código {datos.codigo} ya existe en otro producto");
                    return false;
                }

                datos.fechaLog = DateTime.Now;
                var resultado = repositorio.Actualizar(datos);
                
                if (resultado)
                {
                    log4.Info($"Producto actualizado exitosamente: {datos.Id}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al editar producto: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarStock(int id, int nuevoStock, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando stock del producto {id} a {nuevoStock}");
                
                if (nuevoStock < 0)
                {
                    log4.Warn($"No se puede establecer stock negativo: {nuevoStock}");
                    return false;
                }

                var resultado = repositorio.ActualizarStock(id, nuevoStock, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Stock del producto {id} actualizado exitosamente a {nuevoStock}");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar stock del producto {id}: {ex.Message}", ex);
                return false;
            }
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            try
            {
                log4.Info($"Actualizando estado del producto {id} a IsDeleted: {isdelete}");
                
                var resultado = repositorio.ActualizarEstado(id, isdelete, userLog, fechaLog);
                
                if (resultado)
                {
                    log4.Info($"Estado del producto {id} actualizado exitosamente");
                }
                
                return resultado;
            }
            catch (Exception ex)
            {
                log4.Error($"Error al actualizar estado del producto {id}: {ex.Message}", ex);
                return false;
            }
        }
    }
}
