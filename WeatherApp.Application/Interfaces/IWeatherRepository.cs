using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Interfaces
{
    public interface IWeatherRepository
    {
        Task AddWeatherAsync(CityWeather weather);
        Task<IEnumerable<CityWeather>> GetAllAsync();
        Task DeleteWeatherAsync(int id);
    }
}