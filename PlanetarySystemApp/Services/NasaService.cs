using Newtonsoft.Json;
using PlanetarySystemApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace PlanetarySystemApp.Services
{
    public class NasaService
    {
        private readonly string apiKey = "MfO0shU1YEIp5eiscg4UugKZdLFKbo2osGHT9ehi";

        public async Task<NasaApod> BuscarApodAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://api.nasa.gov/planetary/apod?api_key={apiKey}";

                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<NasaApod>(json);
                }

                return null;
            }
        }
    }
}
