using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace PlanetarySystemApp.Services
{
    public class SolarSystemService
    {
        // Busca os detalhes de um planeta usando a API do Sistema Solar

        private readonly string apiKey = "9f809b96-c866-4269-b4c6-c8f26c2083dc";
        public async Task<JObject> BuscarPlanetaAsync(string planetaNome)
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                string url = $"https://api.le-systeme-solaire.net/rest/bodies?filter[]=englishName,eq,{planetaNome}";

                string response = await client.GetStringAsync(url);

                JObject json = JObject.Parse(response);

                if (json["bodies"] == null || !json["bodies"].Any())
                    throw new Exception($"Planeta não encontrado na API: {planetaNome}");

                return (JObject)json["bodies"][0];
            }
        }
    }
}