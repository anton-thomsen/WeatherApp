using Microsoft.EntityFrameworkCore;
using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Infrastructure.Persistence
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly WeatherDbContext _context;

        public WeatherRepository(WeatherDbContext context)
        {
            _context = context;
        }

        public async Task AddWeatherAsync(CityWeather weather)
        {
            _context.CityWeathers.Add(weather);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<CityWeather>> GetAllAsync()
        {
            return await _context.CityWeathers.ToListAsync();
        }

        public async Task DeleteWeatherAsync(int id)
        {
            var weather = await _context.CityWeathers.FindAsync(id);
            if (weather == null)
            {
                _context.CityWeathers.Remove(weather);
                await _context.SaveChangesAsync();
            }
        }
    }
    
}