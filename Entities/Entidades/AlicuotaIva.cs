using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class AlicuotaIva : Entidad
    {
        public string nombre { get; set; }
        public decimal porcentaje { get; set; }
        public string descripcion { get; set; }
        public bool activo { get; set; }
    }
}
