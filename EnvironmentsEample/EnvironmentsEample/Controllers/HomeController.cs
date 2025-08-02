using Microsoft.AspNetCore.Mvc;

namespace EnvironmentsEample.Controllers
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
