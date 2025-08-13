using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Entidades
{
    public class FacturaDTO
    {
        public int idEstado { get; set; }
        public int idTipoComprobante { get; set; }
        public int idCliente { get; set; } // Agregado para integración con tufacturaapp
        public DateTime fecha { get; set; }
        public decimal total { get; set; }
        public List<FacturaDetalleDTO> detalle { get; set; }
        public FacturaTributoDTO tributo { get; set; }
        public Logs log { get; set; }
    }
}
