using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Infrastructure.APIs 
{
    // The ":" means this class PROMISES to follow the rules of IWeatherApi.
    // Because of this, the rest of the app can trust it.
    public class OpenWeatherMapApi : IWeatherApi
    {
        // FIELD: This variable lives as long as the class lives.
        // We cannot use 'var' here. We must be explicit.
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "3fbba446095a0999235e36f70c12fe80"; 

        // CONSTRUCTOR: This runs once when we create this class.
        // It's like the startup sequence.
        public OpenWeatherMapApi()
        {
            // We "Open the Browser" here so it's ready to use later.
            _httpClient = new HttpClient();
        }

        // METHOD: The actual work.
        // Returns a Task because going to the internet takes time.
        public async Task<CityWeather> GetCurrentWeatherAsync(string cityName)
        {
            // 1. Build the address (using String Interpolation which we declare with the $ and {}).
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={_apiKey}&units=metric";

            try
            {
                // 2. Send the Request.
                // 'await' means: "Pause here, don't freeze the app, wait for the data."
                // <OpenWeatherResponse> tells it: "Fit the data in to this format, which makes us only get the data that we want."
                var response = await _httpClient.GetFromJsonAsync<OpenWeatherResponse>(url);

                // If the internet worked but the JSON was empty/broken.
                if (response == null) return null;

                // 3. Map the Data.
                // We take the JSON shape (response) and turn it into our clean Domain shape (CityWeather).
                return new CityWeather
                {
                    CityName = response.Name,
                    Temperature = response.Main.Temp, // Digging into the nested box
                    DateFetched = DateTime.Now
                };
            }
            catch (Exception e)
            {
                // If the internet is down or the API key is wrong.
                Console.WriteLine($"Error fetching weather: {e.Message}");
                return null;
            }
        }
    }

    // --- DTOs (Data Transfer Objects) ---
    // These classes exist ONLY to match the JSON structure from the website and translate them to C# lingo.

    public class OpenWeatherResponse
    {
        // JsonPropertyName helps us translate the standard for JavaScript camelCase to the standard PascalCase that we use in .NET.
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        // Matches the "main": { ... } object in the JSON. This is because the data we are looking for sits in a "box", so we need to open the box then get the data from the class bellow.
        [JsonPropertyName("main")]
        public MainData Main { get; set; }
    }

    public class MainData
    {
        // Gets the temp from the JSON file.
        [JsonPropertyName("temp")]
        public double Temp { get; set; }
    }
}
