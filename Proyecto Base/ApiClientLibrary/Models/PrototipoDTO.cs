using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class PrototipoDTO
    {
        public string id { get; set; } = string.Empty;
        public string numero { get; set; } = string.Empty;      
        public DateTime fechaEmision { get; set; }
        public DateTime fechaVencimiento { get; set; }
        public string urlArchivo { get; set; } = string.Empty;
        public string mD5 { get; set; } = string.Empty;
        public string estatus { get; set; } = string.Empty;
        public DateTime fechaRegistro { get; set; }
    }
}
