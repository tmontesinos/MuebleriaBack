using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class Ventas : Entidad
    {
        public int idCliente { get; set; }
        public int idUsuario { get; set; }
        public int idMedioPago { get; set; }
        public DateTime fechaVenta { get; set; }
        public decimal totalVenta { get; set; }
        public string estadoVenta { get; set; } // PENDIENTE, COMPLETADA, CANCELADA
        public string sucursal { get; set; } // PINO, MELAMINA
        public string observaciones { get; set; }
    }
}
