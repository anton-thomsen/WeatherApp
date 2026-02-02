using System;

namespace WeatherApp.Domain.Entities
{
    public class CityWeather
    {
        public int Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public DateTime DateFetched { get; set; }

        public override string ToString()
        {
            return $"{CityName}: {Temperature}°C ({DateFetched.ToShortDateString()})";
        }
    }
}