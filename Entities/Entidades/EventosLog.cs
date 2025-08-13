using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class EventosLog : Entidad
    {
        public int idUsuario { get; set; }
        public string accion { get; set; }
        public string modulo { get; set; }
        public string descripcion { get; set; }
        public string datosAnteriores { get; set; }
        public string datosNuevos { get; set; }
        public string ipAddress { get; set; }
        public string userAgent { get; set; }
    }
}
