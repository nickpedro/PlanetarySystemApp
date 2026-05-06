using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetarySystemApp.Models
{
    public class NasaApod
    {
        public string title { get; set; }
        public string explanation { get; set; }
        public string url { get; set; }
        public string date { get; set; }
        public string media_type { get; set; }
    }
}
