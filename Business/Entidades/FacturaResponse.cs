using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Entidades
{
    public class FacturaResponse
    {
        public List<string> errores { get; set; }
        public string cae { get; set; }
        public string pdf { get; set; }
        public string estado { get; set; }
        public string mensaje { get; set; }
        public string codigo_error { get; set; }
    }
}
