using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ConfigurationExample.Controllers
{
    public class HomeController : Controller
    {
        private readonly WeatherApiOptions _options;
        public HomeController(IOptions<WeatherApiOptions> weatherapioptions)
        {
            _options = weatherapioptions.Value;
        }
        [Route("/")]
        public IActionResult Index()
        {
          //  WeatherApiOptions options = _configuration.GetSection("weatherapi").Get<WeatherApiOptions>();
               ViewBag.key= _options.ClientID ;
            ViewBag.value= _options.ClientSecret ;


            return View();
        }
    }
}
