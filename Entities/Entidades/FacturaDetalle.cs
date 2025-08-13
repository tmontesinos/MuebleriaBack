using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class FacturaDetalle : Entidad
    {
        public int idFactura { get; set; }
        public int idUnidadMedida { get; set; }
        public int idProducto { get; set; }
        public int idIva { get; set; }
        public int cantidad { get; set; }
        public string listaPrecios { get; set; }
        public string rg5329 { get; set; }
        public string leyenda { get; set; }
        public decimal precioUnitario { get; set; }
        public decimal bonificacion { get; set; } = 0;
        public decimal Subtotal { get; set; }
        public decimal AlicuotaIva { get; set; }
    }
}
