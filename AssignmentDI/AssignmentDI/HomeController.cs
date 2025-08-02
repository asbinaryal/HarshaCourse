using Microsoft.AspNetCore.Mvc;
using ServiceContracts;

namespace AssignmentDI
{
    public class HomeController : Controller
    {
        private readonly IWeather _weather;
        public HomeController(IWeather weather)
        {
            _weather = weather;
        }
        [Route("/")]
        public IActionResult Index()
        {
            var weatherData = _weather.GetWeatherForecast();
            return View(weatherData);
        }
        [Route("{code?}")]
        public IActionResult getCity(string code)
        {
           var city = _weather.GetWeatherByCity(code);
            return View("getCity",city);
        }
    }
}
