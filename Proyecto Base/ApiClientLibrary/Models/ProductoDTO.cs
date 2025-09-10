using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class ProductoDTO
    {
        public string id { get; set; } = string.Empty;
        public string codigoFabricante { get; set; } = string.Empty;
        public string descripcion { get; set; } = string.Empty;
        public string descripcionCorta { get; set; } = string.Empty;
        public string tipoFabricacion { get; set; } = string.Empty;
        public string unidad { get; set; } = string.Empty;
        public string norma { get; set; } = string.Empty;
        public string prototipo { get; set; } = string.Empty;
        public string estatus { get; set; } = string.Empty;
        public DateTime fechaRegistro { get; set; }
        public List<string> pruebas { get; set; } = new List<string>();
    }
}
