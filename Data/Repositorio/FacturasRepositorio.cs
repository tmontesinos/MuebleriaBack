using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class FacturasRepositorio
    {
        private readonly ApplicationContext context;
        public FacturasRepositorio()
        {
            context = new ApplicationContext();
        }

        public Facturas Obtener(int id)
        {
            Facturas respuesta = null;
            try
            {
                var generado = context.Factura.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null) { 
                    respuesta = generado;
                }
            }
            catch (Exception ex)
            {
                // Log del error si fuera necesario
                throw;
            }
            return respuesta;
        }
        public Facturas ObtenerUltimoRegistro()
        {
            Facturas respuesta = null;
            try
            {
                var generado = context.Factura.OrderByDescending(item => item.Id).FirstOrDefault();
                if (generado != null) { 
                    respuesta = generado;
                }
            }
            catch (Exception ex)
            {
                // Log del error si fuera necesario
                throw;
            }
            return respuesta;
        }
        public bool Insertar(Facturas datos)
        {
            bool respuesta = false;
            try
            {
                context.Factura.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception ex)
            {
                // Log del error si fuera necesario
                throw;
            }
            return respuesta;
        }
    
        public bool ActualizarEstadoFactura(int id,int idEstado,string userLog,DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.Factura.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null) { 
                    generado.idEstado = idEstado;
                    generado.userLog  = userLog;
                    generado.fechaLog = fechaLog;
                    context.SaveChanges();
                    respuesta = true;
                }
            }
            catch (Exception ex)
            {
                // Log del error si fuera necesario
                throw;
            }
            return respuesta;
        }

        public List<Facturas> ObtenerTodos()
        {
            List<Facturas> respuesta = new List<Facturas>();
            try
            {
                respuesta = context.Factura.Where(item => !item.IsDeleted).ToList();
            }
            catch (Exception ex)
            {
                // Log del error si fuera necesario
                throw;
            }
            return respuesta;
        }
    }
}
