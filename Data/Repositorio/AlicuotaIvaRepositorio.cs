using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class AlicuotaIvaRepositorio
    {
        private readonly ApplicationContext context;
        public AlicuotaIvaRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<AlicuotaIva> ObtenerTodos()
        {
            List<AlicuotaIva> respuesta = new List<AlicuotaIva>();
            try
            {
                var datos = context.AlicuotaIva.Where(item => !item.IsDeleted).ToList();
                if (datos.Count() > 0)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public AlicuotaIva Obtener(int id)
        {
            AlicuotaIva respuesta = null;
            try
            {
                var datos = context.AlicuotaIva.Where(item => item.Id.Equals(id) && !item.IsDeleted).FirstOrDefault();
                if (datos != null)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public AlicuotaIva ObtenerPorNombre(string nombre)
        {
            AlicuotaIva respuesta = null;
            try
            {
                var datos = context.AlicuotaIva.Where(item => item.nombre.Equals(nombre) && !item.IsDeleted).FirstOrDefault();
                if (datos != null)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public AlicuotaIva ObtenerPorPorcentaje(decimal porcentaje)
        {
            AlicuotaIva respuesta = null;
            try
            {
                var datos = context.AlicuotaIva.Where(item => item.porcentaje.Equals(porcentaje) && !item.IsDeleted).FirstOrDefault();
                if (datos != null)
                {
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Insertar(AlicuotaIva datos)
        {
            bool respuesta = false;
            try
            {
                var valido = context.AlicuotaIva.Where(item => item.nombre.Equals(datos.nombre) && !item.IsDeleted).FirstOrDefault();
                if (valido == null)
                {
                    context.AlicuotaIva.Add(datos);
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

        public bool Editar(AlicuotaIva datos)
        {
            bool respuesta = false;
            try
            {
                var existente = context.AlicuotaIva.Where(item => item.Id.Equals(datos.Id) && !item.IsDeleted).FirstOrDefault();
                if (existente != null)
                {
                    existente.nombre = datos.nombre;
                    existente.porcentaje = datos.porcentaje;
                    existente.descripcion = datos.descripcion;
                    existente.activo = datos.activo;
                    existente.userLog = datos.userLog;
                    existente.fechaLog = datos.fechaLog;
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
                var existente = context.AlicuotaIva.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (existente != null)
                {
                    existente.IsDeleted = isdelete;
                    existente.userLog = userLog;
                    existente.fechaLog = fechaLog;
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
