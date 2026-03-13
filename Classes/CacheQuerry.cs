using System.ComponentModel.DataAnnotations;

namespace SunBus.Classes
{
    public class CacheQuerry
    {
        public CacheQuerry(string linea, string jsonContent)
        {
            this.linea = linea;
            this.jsonContent = jsonContent;
        }

        [Required]
        public string linea { get; set; }

        public string jsonContent { get; set; }

    }
}
