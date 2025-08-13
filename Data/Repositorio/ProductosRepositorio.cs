using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class ProductosRepositorio
    {
        private readonly ApplicationContext context;
        
        public ProductosRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<Productos> ObtenerTodos()
        {
            List<Productos> respuesta = new List<Productos>();
            try
            {
                respuesta = context.Productos.Where(item => !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Productos Obtener(int id)
        {
            Productos respuesta = null;
            try
            {
                respuesta = context.Productos.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Productos> ObtenerPorCategoria(int idCategoria)
        {
            List<Productos> respuesta = new List<Productos>();
            try
            {
                respuesta = context.Productos.Where(item => item.idCategoria.Equals(idCategoria) && !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Productos ObtenerPorCodigo(string codigo)
        {
            Productos respuesta = null;
            try
            {
                respuesta = context.Productos.Where(item => item.codigo.Equals(codigo) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Productos> ObtenerConStockBajo(int stockMinimo = 10)
        {
            List<Productos> respuesta = new List<Productos>();
            try
            {
                respuesta = context.Productos.Where(item => item.stock <= stockMinimo && !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(Productos datos)
        {
            int respuesta = 0;
            try
            {
                context.Productos.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(Productos datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Productos.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.idCategoria = datos.idCategoria;
                    generado.codigo = datos.codigo;
                    generado.nombre = datos.nombre;
                    generado.precio = datos.precio;
                    generado.stock = datos.stock;
                    generado.userLog = datos.userLog;
                    generado.fechaLog = datos.fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool ActualizarStock(int id, int nuevoStock, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Productos.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.stock = nuevoStock;
                    generado.userLog = userLog;
                    generado.fechaLog = fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Productos.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.IsDeleted = isdelete;
                    generado.userLog = userLog;
                    generado.fechaLog = fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
    }
}
