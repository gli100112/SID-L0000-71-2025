using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiClientLibrary.Models
{
    public class DetalleFabricacionDTO
    {
        public string contratoId { get; set; } = string.Empty;
        public string tipoContrato { get; set; } = string.Empty;
        public string partidaContratoId { get; set; } = string.Empty;
        public string descripcionPartida { get; set; } = string.Empty;
        public string unidad { get; set; } = string.Empty;
        public int cantidadOriginalContrato { get; set; } = 0;
        public int cantidadAFabricar { get; set; } = 0;
    }
}
