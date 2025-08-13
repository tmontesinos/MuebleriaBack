using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Entidades
{
    public class ActualizarEstados
    {
        public int id { get; set; }
        public bool isdelete { get; set; }
        public Logs log {  get; set; }
    }
}
