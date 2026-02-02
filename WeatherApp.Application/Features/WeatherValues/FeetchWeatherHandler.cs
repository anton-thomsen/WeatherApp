using WeatherApp.Application.Interfaces;
using WeatherApp.Domain.Entities;

namespace WeatherApp.Application.Features.WeatherValues
{
    public class FetchWeatherHandler
    {
        private readonly IWeatherApi _weatherApi;
        private readonly IWeatherRepository _weatherRepository;

        public FetchWeatherHandler(IWeatherApi weatherApi, IWeatherRepository weatherRepository)
        {
            
        }
    }
}