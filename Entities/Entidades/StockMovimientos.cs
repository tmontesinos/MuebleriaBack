using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class StockMovimientos : Entidad
    {
        public int idProducto { get; set; }
        public int idTipoMovimiento { get; set; } // ENTRADA O SALIDA
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public string motivo { get; set; }
        public int? idVenta { get; set; }
        public int? idFactura { get; set; }
    }
}
