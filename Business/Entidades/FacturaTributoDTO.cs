using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Entidades
{
    public class FacturaTributoDTO
    {
        public int regimen { get; set; }
        public decimal baseImponible { get; set; }
        public decimal alicuota { get; set; }
        public decimal total { get; set; }
        public string descripcion { get; set; }
    }
}
