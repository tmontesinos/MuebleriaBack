using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class Clientes : Entidad
    {
        public string apellidoYnombre { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }
        public string localidad { get; set; }
        public string provincia { get; set; }
        public string codigoPostal { get; set; }
        public string cuit { get; set; }
        public string tipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string condicionIva { get; set; }
    }
}
