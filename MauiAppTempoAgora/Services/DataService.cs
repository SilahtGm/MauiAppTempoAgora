using MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            // Chave de acesso à API do OpenWeatherMap
            string chave = "262e2b2e8f25513ee103f38e9a933672";

            // URL para obter a previsão do tempo para a cidade especificada
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={cidade}&units=metric&appid={chave}";

            // Realiza a requisição HTTP para obter os dados do tempo
            using (HttpClient Client = new HttpClient())
            {
                // Envia a requisição GET para a URL e aguarda a resposta
                HttpResponseMessage resp = await Client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    // Lê a resposta JSON e converte para um objeto Tempo
                    string json = await resp.Content.ReadAsStringAsync();

                    // Analisa o JSON usando JObject para extrair os dados necessários
                    var rascunho = JObject.Parse(json);

                    DateTime time = new();
                    DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                    DateTime sunset= time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();
                    
                    // Cria um objeto Tempo com os dados extraídos do JSON
                    t = new()
                    {
                        lon = (double)rascunho["coord"]["lon"],
                        lat = (double)rascunho["coord"]["lat"],
                        temp_min = (double)rascunho["main"]["temp_min"],
                        temp_max = (double)rascunho["main"]["temp_max"],
                        visibility = (int)rascunho["visibility"],
                        speed = (double)rascunho["wind"]["speed"],
                        main = (string)rascunho["weather"][0]["main"],
                        description = (string)rascunho["weather"][0]["description"],
                        sunrise = sunrise.ToString(),
                        sunset = sunset.ToString()
                    };
                }
                else if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new Exception("Cidade não encontrada. Verifique o nome e tente novamente.");
                }
                else
                {
                    throw new Exception("Erro ao consultar a API.");
                }
            }
            return t;
        }
    }
}
