using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class SucursalesRepositorio
    {
        private readonly ApplicationContext context;
        
        public SucursalesRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<Sucursales> ObtenerTodos()
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                respuesta = context.Sucursales.Where(item => !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Sucursales Obtener(int id)
        {
            Sucursales respuesta = null;
            try
            {
                respuesta = context.Sucursales.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Sucursales> ObtenerActivas()
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                respuesta = context.Sucursales.Where(item => item.activa && !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Sucursales> ObtenerPorTipoProducto(string tipoProducto)
        {
            List<Sucursales> respuesta = new List<Sucursales>();
            try
            {
                respuesta = context.Sucursales.Where(item => 
                    item.tipoProducto.Equals(tipoProducto) && 
                    item.activa && 
                    !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Sucursales ObtenerPorNombre(string nombre)
        {
            Sucursales respuesta = null;
            try
            {
                respuesta = context.Sucursales.Where(item => 
                    item.nombre.Equals(nombre) && 
                    !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(Sucursales datos)
        {
            int respuesta = 0;
            try
            {
                context.Sucursales.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(Sucursales datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Sucursales.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.nombre = datos.nombre;
                    generado.direccion = datos.direccion;
                    generado.telefono = datos.telefono;
                    generado.email = datos.email;
                    generado.tipoProducto = datos.tipoProducto;
                    generado.activa = datos.activa;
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

        public bool ActualizarEstado(int id, bool activa, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Sucursales.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.activa = activa;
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

        public bool ActualizarEstadoEliminacion(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Sucursales.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
