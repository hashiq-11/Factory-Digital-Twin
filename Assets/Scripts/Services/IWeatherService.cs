using System;
using FactoryDigitalTwin.Data;

namespace FactoryDigitalTwin.Services
{
    public interface IWeatherService
    {
        event Action<WeatherData> OnWeatherUpdated;
        event Action<string> OnWeatherError;
        WeatherData CurrentWeather { get; }
        void FetchWeather();
    }
}
