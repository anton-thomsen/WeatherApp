using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Infrastructure.APIs
{
    public class OpenWeatherMapApi : IWeatherApi
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "3fbba446095a0999235e36f70c12fe80";

        public OpenWeatherMapApi()
        {
            _httpClient = new HttpClient();
        }

        public async Task<CityWeather> GetCurrentWeatherAsync(string cityName)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={_apiKey}&units=metric";

            try
            {
                var response = await _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url);

                if (response == null) return null;

                return new CityWeather
                {
                    CityName = response.Name,
                    Temperature = response.Main.Temp,
                    DateFetched = DateTime.Now
                };
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error fetching weather: {e.Message}");
                return null;
            }
        }
    }

    public class OpenWeatherResponse
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        [JsonPropertyName("main")]
        public MainData Main { get; set; }
    }

    public class MainData
    {
        [JsonPropertyName("temp")]
        public double Temp { get; set; }
    }
}