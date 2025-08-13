using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Entidades
{
    public class VentaDTO
    {
        public int idCliente { get; set; }
        public int idUsuario { get; set; }
        public int idMedioPago { get; set; }
        public DateTime fechaVenta { get; set; }
        public decimal totalVenta { get; set; }
        public string estadoVenta { get; set; }
        public string sucursal { get; set; }
        public string observaciones { get; set; }
        public List<VentaDetalleDTO> detalle { get; set; }
        public Logs log { get; set; }
    }
}
