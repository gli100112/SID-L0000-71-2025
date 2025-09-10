using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class OrdenFabricacionDTO
    {
        public string id { get; set; } = string.Empty;
        public string claveOrdenFabricacion { get; set; } = string.Empty;
        public string loteFabricacion { get; set; } = string.Empty;
        public string idProducto { get; set; } = string.Empty;
        public List<DetalleFabricacionDTO> DetalleFabricacion { get; set; } = new List<DetalleFabricacionDTO>();
    }

}

