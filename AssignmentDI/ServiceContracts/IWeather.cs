using Models;

namespace ServiceContracts
{
    public interface IWeather
    {
        public List<CityWeather> GetWeatherForecast();
        public CityWeather? GetWeatherByCity(string cityCode);

    }
}
