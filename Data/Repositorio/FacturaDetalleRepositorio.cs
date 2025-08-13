using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class FacturaDetalleRepositorio
    {
        private readonly ApplicationContext context;
        public FacturaDetalleRepositorio()
        {
            context = new ApplicationContext();
        }


        public List<FacturaDetalle> ObtenerPorFactura(int idFactura)
        {
            List<FacturaDetalle> respuesta = new List<FacturaDetalle>();
            try
            {
                var generados = context.FacturaDetalle.Where(item => item.idFactura.Equals(idFactura)).ToList();
                if(generados.Count() > 0)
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
        //CRUD
        public bool Insertar(FacturaDetalle datos)
        {
            bool respuesta = false;
            try
            {
                context.FacturaDetalle.Add(datos);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {

                throw;
            }
            return respuesta;
        }

        public bool ActualizarEstado(int id,bool isdeleted,string userLog,DateTime fechaLog) { 
            bool respuesta = false;
            try
            {
                var generado = context.FacturaDetalle.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if(generado != null)
                {
                    generado.IsDeleted = isdeleted;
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
