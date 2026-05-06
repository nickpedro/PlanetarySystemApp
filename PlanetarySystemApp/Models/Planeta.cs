using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlanetarySystemApp.Models
{
    public class Planeta
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool TemLuas { get; set; }
        public int QuantidadeLuas { get; set; }
        public string Elementos { get; set; }
        public string Descricao { get; set; }
        public string UrlImagem { get; set; }
    }
}
