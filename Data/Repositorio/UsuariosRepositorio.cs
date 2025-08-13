using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class UsuariosRepositorio
    {
        private readonly ApplicationContext context;
        
        public UsuariosRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<Usuarios> ObtenerTodos()
        {
            List<Usuarios> respuesta = new List<Usuarios>();
            try
            {
                respuesta = context.Usuarios.Where(item => !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Usuarios Obtener(int id)
        {
            Usuarios respuesta = null;
            try
            {
                respuesta = context.Usuarios.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Usuarios ObtenerPorCorreo(string correo)
        {
            Usuarios respuesta = null;
            try
            {
                respuesta = context.Usuarios.Where(item => item.correo.Equals(correo) && !item.IsDeleted).FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Usuarios> ObtenerPorSucursal(string sucursal)
        {
            List<Usuarios> respuesta = new List<Usuarios>();
            try
            {
                respuesta = context.Usuarios.Where(item => item.sucursal.Equals(sucursal) && !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public List<Usuarios> ObtenerPorPerfil(int idPerfil)
        {
            List<Usuarios> respuesta = new List<Usuarios>();
            try
            {
                respuesta = context.Usuarios.Where(item => item.idPerfil.Equals(idPerfil) && !item.IsDeleted).ToList();
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public int Insertar(Usuarios datos)
        {
            int respuesta = 0;
            try
            {
                context.Usuarios.Add(datos);
                context.SaveChanges();
                respuesta = datos.Id;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Actualizar(Usuarios datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Usuarios.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.nombre = datos.nombre;
                    generado.correo = datos.correo;
                    generado.clave = datos.clave;
                    generado.idPerfil = datos.idPerfil;
                    generado.activo = datos.activo;
                    generado.sucursal = datos.sucursal;
                    generado.ultimoAcceso = datos.ultimoAcceso;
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

        public bool ActualizarEstado(int id, bool activo, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Usuarios.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.activo = activo;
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
