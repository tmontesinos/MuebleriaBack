using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class CategoriaRepositorio
    {
        private readonly ApplicationContext context;
        public CategoriaRepositorio()
        {
            context = new ApplicationContext();
        }
        
        public List<Categoria> ObtenerTodos() { 
            List<Categoria> respuesta = new List<Categoria>();
            try
            {
                var datos = context.Categoria.ToList();
                if (datos.Count() > 0) { 
                    respuesta = datos;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        
        public Categoria Obtener(int id) {
            Categoria respuesta = null;
            try
            {
                var datos = context.Categoria.Where(item => item.Id.Equals(id)).FirstOrDefault();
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
        
        //CRUD
        public bool Insertar(Categoria datos)
        {
            bool respuesta = false;
            try
            {
                var valido = context.Categoria.Where(item =>  item.nombre.Equals(datos.nombre)).FirstOrDefault();
                if (valido == null) { 
                    context.Categoria.Add(datos);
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
        public bool Editar(Categoria datos)
        {
            bool respuesta = false;
            try
            {
                var existente = context.Categoria.Where(item => item.Id.Equals(datos.Id)).FirstOrDefault();
                if (existente != null)
                {
                    existente.nombre   = datos.nombre;
                    existente.userLog  = datos.userLog;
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
        public bool ActualizarEstado(int id,bool isdelete,string userLog,DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var existente = context.Categoria.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (existente != null) {
                    existente.IsDeleted = isdelete;
                    existente.userLog   = userLog;
                    existente.fechaLog  = fechaLog;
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
