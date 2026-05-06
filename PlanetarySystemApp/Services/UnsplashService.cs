using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace PlanetarySystemApp.Services
{
    public class UnsplashService
    {
        private readonly string accessKey = "9ZEUZmlWwzUKWdABFy7bfoV9ytjRyHvOnOwSiQHjcaM";

        // Busca uma imagem do planeta usando a API do Unsplash
        public async Task<string> BuscarImagemAsync(string nomePlaneta)
        {
            using (HttpClient client = new HttpClient())
            {
                string url = $"https://api.unsplash.com/search/photos?query={nomePlaneta}&client_id={accessKey}";

                var response = await client.GetStringAsync(url);

                var json = JObject.Parse(response);

                var imagemUrl = json["results"]?[0]?["urls"]?["regular"]?.ToString();

                return imagemUrl;
            }
        }
    }
}