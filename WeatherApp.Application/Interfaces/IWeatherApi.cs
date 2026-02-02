using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Interfaces
{
    public interface IWeatherApi
    {
        Task<CityWeather> GetCurrentWeatherAsync(string cityName);
    }
}