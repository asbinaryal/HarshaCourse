using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using pvAssignment.Models;

namespace pvAssignment.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            List<CityWeather> cityWeatherList = new List<CityWeather>
            {
                new CityWeather
                {
                    CityUniqueCode = "NYC",
                    CityName = "New York City",
                    DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                    TemperatureFahrenheit = 33
                },
                  new CityWeather
                {
                CityUniqueCode = "LON",
                CityName = "London",
                DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                TemperatureFahrenheit = 60

                 },
                   new CityWeather
                {
                CityUniqueCode = "PAR",
                CityName = "Paris",
                DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                TemperatureFahrenheit = 82
                }
            };
            return View(cityWeatherList);
        }
        [Route("temp/{code?}")]
        public IActionResult cityTemp(string code)
        {
            
                List<CityWeather> cityWeatherList = new List<CityWeather>
            {
                new CityWeather
                {
                CityUniqueCode = "NYC",
                CityName = "New York City",
                DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                TemperatureFahrenheit = 33
                },
                  new CityWeather
                {
                CityUniqueCode = "LON",
                CityName = "London",
                DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                TemperatureFahrenheit = 60

                },
                   new CityWeather
                {
                CityUniqueCode = "PAR",
                CityName = "Paris",
                DateAndTime = Convert.ToDateTime("2030-02-02 08:00:00"),
                TemperatureFahrenheit = 82
                }
            };
            if(code == null)
            {
                return NotFound("City code is required.");
            }
            CityWeather? Temperature = cityWeatherList.Where(c => c.CityUniqueCode == code).FirstOrDefault();
            if(Temperature == null)
            {
                return NotFound($"City with code {code} not found.");
            }
            return View(Temperature);
        }
    }
}
