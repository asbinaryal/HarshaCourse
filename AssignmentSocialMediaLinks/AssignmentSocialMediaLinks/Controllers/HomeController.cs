using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AssignmentSocialMediaLinks.Controllers
{

    public class HomeController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly SocialMediaLinksOptions _socialMediaLinksOptions;
        public HomeController(IOptions<SocialMediaLinksOptions> socialMediaLinksOptions,
            IWebHostEnvironment webHostEnvironment)
        {
            _socialMediaLinksOptions = socialMediaLinksOptions.Value;
            _env = webHostEnvironment;
        }
        [Route("/")]
        public IActionResult Index()
        {
            if (_env.IsDevelopment())
            {
                ViewBag.Youtube = _socialMediaLinksOptions.Youtube;
                ViewBag.Twitter = _socialMediaLinksOptions.Twitter;
                ViewBag.Facebook = _socialMediaLinksOptions.Facebook;
            }
            else
            {
                ViewBag.Youtube = _socialMediaLinksOptions.Youtube;
                ViewBag.Twitter = _socialMediaLinksOptions.Twitter;
                ViewBag.Facebook = _socialMediaLinksOptions.Facebook;
                ViewBag.Instagram = _socialMediaLinksOptions.Instagram;
            }


            return View();
        }
    }
}
