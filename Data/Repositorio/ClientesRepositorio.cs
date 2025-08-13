using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class ClientesRepositorio
    {
        private readonly ApplicationContext context;
        public ClientesRepositorio()
        {
            context = new ApplicationContext();
        }
        public List<Clientes> ObtenerTodos()
        {
            List<Clientes> respuesta = new List<Clientes>();
            try
            {
                var generados = context.Clientes.ToList();
                if (generados.Count() > 0)
                {
                    respuesta = generados;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public Clientes Obtener( int id)
        {
            Clientes respuesta = null;
            try
            {
                var generados = context.Clientes.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generados != null) { 
                    respuesta = generados;
                }
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public Clientes ObtenerPorDni(int dni)
        {
            Clientes respuesta = null;
            try
            {
                var generado = context.Clientes.Where(item => item.numeroDocumento.Equals(dni)).FirstOrDefault();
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
        public bool Insertar(Clientes datos)
        {
            bool respuesta = false;
            try
            {
                context.Clientes.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }
        public bool Editar(Clientes datos)
        {
            bool respuesta = false;
            try
            {
                var generado =  context.Clientes.Where(item =>item.Id.Equals(datos.Id)).FirstOrDefault();
                if (generado != null) {
                    generado.apellidoYnombre = datos.apellidoYnombre;
                    generado.email           = datos.email;
                    generado.telefono        = datos.telefono;
                    generado.direccion       = datos.direccion;
                    generado.localidad       = datos.localidad;
                    generado.provincia       = datos.provincia;
                    generado.codigoPostal    = datos.codigoPostal;
                    generado.cuit            = datos.cuit;
                    generado.tipoDocumento   = datos.tipoDocumento;
                    generado.numeroDocumento = datos.numeroDocumento;
                    generado.condicionIva    = datos.condicionIva;
                    generado.userLog         = datos.userLog;
                    generado.fechaLog        = datos.fechaLog;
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
                var generado = context.Clientes.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.IsDeleted = isdelete;
                    generado.userLog   = userLog;
                    generado.fechaLog  = fechaLog;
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
