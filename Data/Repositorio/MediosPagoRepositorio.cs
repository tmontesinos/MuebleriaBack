using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class MediosPagoRepositorio
    {
        private readonly ApplicationContext context;
        public MediosPagoRepositorio()
        {
            context = new ApplicationContext();
        }
        public List<MediosPagos> ObtenerTodos()
        {
            List<MediosPagos> respuesta = new List<MediosPagos>();
            try
            {
                var existentes = context.MediosPagos.ToList();
                if (existentes.Count() > 0)
                {
                    respuesta = existentes;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public MediosPagos Obtener(int id)
        {
            MediosPagos respuesta = null;
            try
            {
                var generado = context.MediosPagos.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    respuesta = generado;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public MediosPagos ObtenerPorNombre(string nombre)
        {
            MediosPagos respuesta = null;
            try
            {
                var generado = context.MediosPagos.Where(item => item.nombre.Equals(nombre)).FirstOrDefault();
                if (generado != null)
                {
                    respuesta = generado;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        //CRUD
        public bool Insertar(MediosPagos datos)
        {
            bool respuesta = false;
            try
            {
                context.MediosPagos.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public bool Editar(MediosPagos datos)
        {
            bool respuesta = false;
            try
            {
                var generado = context.MediosPagos.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.nombre = datos.nombre;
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
        public bool ActualizarEstado(int id, bool isdelete, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.MediosPagos.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
