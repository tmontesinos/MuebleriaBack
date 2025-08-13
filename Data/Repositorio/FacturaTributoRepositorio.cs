using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities.Entidades;

namespace Data.Repositorio
{
    public class FacturaTributoRepositorio
    {
        private readonly ApplicationContext context;
        public FacturaTributoRepositorio()
        {
            context = new ApplicationContext();
        }


        public FacturaTributo ObtenerPorFactura(int idFactura)
        {
            FacturaTributo respuesta = null;
            try
            {
                var generado = context.FacturaTributo.Where(item => item.idFactura.Equals(idFactura)).FirstOrDefault();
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
        public bool Insertar(FacturaTributo tributo)
        {
            bool respuesta = false;
            try
            {
                context.FacturaTributo.Add(tributo);
                context.SaveChanges();
                respuesta = true;
            }
            catch (Exception)
            {
                throw;
            }
            return respuesta;
        }

        public bool ActualizarEstado(int id, bool isdeleted, string userLog, DateTime fechaLog)
        {
            bool respuesta = false;
            try
            {
                var generado = context.FacturaTributo.Where(item => item.Id.Equals(id)).FirstOrDefault();
                if (generado != null)
                {
                    generado.IsDeleted = isdeleted;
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
