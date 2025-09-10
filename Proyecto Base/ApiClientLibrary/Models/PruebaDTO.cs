using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class PruebaDTO
    {
        public string id { get; set; } = string.Empty;
        public string nombre { get; set; } = string.Empty;
        public string estatus { get; set; } = string.Empty;
        public string tipoPrueba { get; set; } = string.Empty;
        public string tipoResultado { get; set; } = string.Empty;
        public DateTime fechaRegistro { get; set; }
    }
}
