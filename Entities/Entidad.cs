using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Entidad
    {
        [Column("id")]
        public int Id { get; set; }
        [Column("isdeleted")]
        [DefaultValue(0)]
        public bool IsDeleted { get; set; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
        [Column("fechaCreacion")]
        public DateTime? fechaCreacion { get; set; }
        
        [Column("userLog")]
        public string userLog { get; set; }
        [Column("fechaLog")]
        public DateTime? fechaLog { get; set; }
    }
}
