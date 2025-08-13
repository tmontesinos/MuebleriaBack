using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class PerfilesRepositorio
    {
        private readonly ApplicationContext context;
        public PerfilesRepositorio()
        {
            context = new ApplicationContext();
        }

        public List<Perfiles> ObtenerTodos()
        {
            List<Perfiles> respuesta = new List<Perfiles>();
            try
            {
                var existentes  = context.Perfiles.ToList();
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
        public Perfiles Obtener(int id)
        {
            Perfiles respuesta = null;
            try
            {
                var existentes = context.Perfiles.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (existentes != null)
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
        public Perfiles ObtenerPorNombre(string nombre)
        {
            Perfiles respuesta = null;
            try
            {
                var existente = context.Perfiles.Where(item => item.nombre.Equals(nombre)).FirstOrDefault();
                if (existente != null) 
                { 
                    respuesta = existente;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool Insertar(Perfiles datos)
        {
            bool respuesta = false;
            try
            {
               context.Perfiles.Add(datos);
               context.SaveChanges();
               respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public bool Editar(Perfiles datos)
        {
            bool respuesta = false;
            try
            {
                var existente = context.Perfiles.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if(existente != null)
                {
                    existente.nombre   = datos.nombre;
                    existente.fechaLog = datos.fechaLog;
                    existente.userLog  = datos.userLog;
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
        public bool ActualizarEstado(int id,bool isdelete,string userLog,DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var existente = context.Perfiles.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (existente != null)
                {
                    existente.IsDeleted = isdelete;
                    existente.fechaLog =fechaLog;
                    existente.userLog = userLog;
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
