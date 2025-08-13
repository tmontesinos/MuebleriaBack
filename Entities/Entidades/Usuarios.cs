using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class Usuarios : Entidad
    {
        public string nombre { get; set; }
        public string clave { get; set; }
        public string correo { get; set; }
        public int idPerfil { get; set; }
        public bool activo { get; set; }
        public string sucursal { get; set; } // PINO, MELAMINA
        public DateTime? ultimoAcceso { get; set; }
    }
}
