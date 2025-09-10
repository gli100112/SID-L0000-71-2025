using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class ValorReferenciaDTO
    {
        public string id { get; set; } = string.Empty;
        public string idProducto { get; set; } = string.Empty;
        public string idPrueba { get; set; } = string.Empty;
        public int valor { get; set; }
        public int valor2 { get; set; }
        public string unidad { get; set; } = string.Empty;
        public string comparacion { get; set; } = string.Empty;
        public DateTime fechaRegistro { get; set; }
    }
}
