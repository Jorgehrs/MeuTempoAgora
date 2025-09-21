using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;
using System.Net.Http;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;
            string chave = "6135072afe7f6cec1537d5cb08a5a1a2";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            try
            {
                using HttpClient client = new HttpClient();
                HttpResponseMessage resp = await client.GetAsync(url).ConfigureAwait(false);

                // Cidade não encontrada
                if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cidade não encontrada. Verifique o nome e tente novamente.");
                }

                // Lança exceção se o status for erro
                resp.EnsureSuccessStatusCode();

                string json = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                var rascunho = JObject.Parse(json);

                // Conversão de timestamps (em segundos desde epoch)
                long sunriseTimestamp = rascunho["sys"]?["sunrise"]?.Value<long>() ?? 0;
                long sunsetTimestamp = rascunho["sys"]?["sunset"]?.Value<long>() ?? 0;

                DateTime sunrise = DateTimeOffset.FromUnixTimeSeconds(sunriseTimestamp).ToLocalTime().DateTime;
                DateTime sunset = DateTimeOffset.FromUnixTimeSeconds(sunsetTimestamp).ToLocalTime().DateTime;

                // Monta o objeto Tempo com os dados da API
                t = new Tempo
                {
                    lat = rascunho["coord"]?["lat"]?.Value<double>() ?? 0,
                    lon = rascunho["coord"]?["lon"]?.Value<double>() ?? 0,
                    description = rascunho["weather"]?[0]?["description"]?.ToString(),
                    main = rascunho["weather"]?[0]?["main"]?.ToString(),
                    temp_min = rascunho["main"]?["temp_min"]?.Value<double>() ?? 0,
                    temp_max = rascunho["main"]?["temp_max"]?.Value<double>() ?? 0,
                    speed = rascunho["wind"]?["speed"]?.Value<double>() ?? 0,
                    visibility = rascunho["visibility"]?.Value<int>() ?? 0,
                    sunrise = sunrise.ToString("HH:mm"),
                    sunset = sunset.ToString("HH:mm"),
                };
            }
            catch (HttpRequestException)
            {
                throw new Exception("Sem conexão com a internet. Verifique sua rede.");
            }
            catch (Exception ex)
            {
                // Rethrow com mensagem mais amigável se necessário
                throw new Exception($"Erro ao obter dados da previsão: {ex.Message}");
            }

            return t;
        }
    }
}



