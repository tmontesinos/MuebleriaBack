using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class FacturaTributo : Entidad
    {
        public int idFactura { get; set; }
        [Required]
        public int regimen { get; set; }

        [Required]
        public decimal baseImponible { get; set; }

        [Required]
        public decimal alicuota { get; set; }

        [Required]
        public decimal total { get; set; }

        public string descripcion { get; set; }
    }
}
