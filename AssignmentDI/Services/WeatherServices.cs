using Models;
using ServiceContracts;

namespace Services
{
    public class WeatherServices : IWeather
    {
        private readonly List<CityWeather> _cityWeathers;
        public WeatherServices()
        {
            List<CityWeather> cityWeathers = new List<CityWeather>
            {
                 new CityWeather
                 {
                     CityUniqueCode = "NYC",
                     cityName = "New York",
                     DateAndTime = DateTime.Now.ToString("1233-12-32 12:12:32"),
                     TemperatureFahrenheit = 75
                 },
                new CityWeather
                {
                    CityUniqueCode = "LAX",
                    cityName = "Los Angeles",
                    DateAndTime = DateTime.Now.ToString("1211-04-12 09:12:21"),
                    TemperatureFahrenheit = 80
                },
                new CityWeather
                {
                    CityUniqueCode = "CHI",
                    cityName = "Chicago",
                    DateAndTime = DateTime.Now.ToString("2013-11-31 08:21:32"),
                    TemperatureFahrenheit = 70
                }
            };
            _cityWeathers = cityWeathers;
        }

        public CityWeather? GetWeatherByCity(string cityCode)
        {
            CityWeather data = _cityWeathers.FirstOrDefault(x => x.CityUniqueCode == cityCode);

            return data;
        }

        public List<CityWeather> GetWeatherForecast()
        {
            return _cityWeathers;
        }
    }
}
