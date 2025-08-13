using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class Productos : Entidad
    {
        public int idCategoria { get; set; }
        public string codigo { get; set; }
        public string nombre { get; set; }
        public decimal precio { get; set; }
        public int stock { get; set; }
        public int stockMinimo { get; set; } // TODO: Campo agregado para control de stock mínimo según requerimientos
    }
}
