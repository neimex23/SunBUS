using System.ComponentModel.DataAnnotations;

namespace SunBus.Classes
{
    public class LineaInfo
    {
        [Required]
        public string linea { get; set; }
        public string variante { get; set; }
        public string origen { get; set; }
        public string destino { get; set; }

        public List<LineaRecoridoInfo> recoridoInfos { get; set; }
    }

    public class LineaRecoridoInfo
    {
        [Required]
        public int parada_id { get; set; }

        public string nombre { get; set; }

        public double latitud { get; set; }

        public double longitud { get; set; }

        public int orden { get; set; }
    }
}
