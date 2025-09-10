using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class InstrumentoDTO
    {
        public string id { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string numeroSerie { get; set; } = string.Empty;
        public DateTime fechaCalibracion { get; set; }
        public DateTime fechaVencimientoCalibracion { get; set; }
        public string urlArchivo { get; set; } = string.Empty;
        public string mD5 { get; set; } = string.Empty;
        public string estatus { get; set; } = string.Empty;
        public DateTime fechaRegistro { get; set; }
    }
}
