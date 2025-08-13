using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Entidades
{
    public class Facturas : Entidad
    {
        public int idEstado { get; set; }
        public int idTipoComprobante { get; set; }
        public int idCliente { get; set; }
        public DateTime fecha { get; set; }
        public decimal total { get; set; }
        
        // Campos para integración con TuFacturaApp
        public string CAE { get; set; } // Código de Autorización Electrónico
        public string PDF { get; set; } // Ruta o referencia al PDF generado
        public string CAECancelacion { get; set; } // CAE de la cancelación
        public DateTime? FechaCancelacionAFIP { get; set; } // Fecha de cancelación en AFIP
        
        // Campos adicionales para sincronización y trazabilidad
        public string TuFacturaAppId { get; set; } // ID externo en TuFacturaApp
        public DateTime? FechaSincronizacionTuFacturaApp { get; set; } // Última sincronización
        public string EstadoTuFacturaApp { get; set; } // Estado en TuFacturaApp (PENDIENTE, APROBADO, RECHAZADO, CANCELADO)
        public string MotivoCancelacion { get; set; } // Motivo de cancelación
        public bool SincronizadoTuFacturaApp { get; set; } // Flag de sincronización
        public string ErrorTuFacturaApp { get; set; } // Último error de TuFacturaApp
        public int? IntentosSincronizacion { get; set; } // Contador de intentos de sincronización
    }
}
