using Microsoft.AspNetCore.Mvc;
using ModelValidationsExample.CustomModelBinders;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.Controllers
{
    public class HomeController : Controller
    {
        [Route("Register")]
        public IActionResult Index(/* [ModelBinder(BinderType= typeof(PersonModelBinder))]*/ Person person,[FromHeader
            (Name ="User-Agent")] string UserAgent)
        {
            if (! ModelState.IsValid)
            {
                string errors=   string.Join("\n",
                ModelState.Values.SelectMany(value=>value.Errors).Select(err=> err.ErrorMessage));
                return BadRequest(errors);
            }
            return Content($"{person}, {UserAgent}");
        }
    }
}
