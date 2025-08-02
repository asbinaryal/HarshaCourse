using IActionResultExample.Models;
using Microsoft.AspNetCore.Mvc;

namespace IActionResultExample.Controllers
{
    public class HomeController : Controller
    {

        [Route("book/{bookId?}/{isloggedin?}")]
        public IActionResult Index(int? bookId, [FromRoute] bool? isloggedin, Book book)
        {
            
            
      if(bookId.HasValue==false)
            {
                Response.StatusCode = 400; // Bad Request
                return Content($"boodid not supplied...stat  ");
            }
           
            //int bookId = Convert.ToInt16(ControllerContext.HttpContext.Request.Query["bookid"]);

            if (bookId > 1000)
            {
                return Content("bookid is cant be more than 1000");
            }
            if ( isloggedin==false)
            
            { 
                Response.StatusCode = 401; // Unauthorized
                return Content("You are not logged in, please login");
            }

         //   return new RedirectToActionResult("Book", "Store", new { });

            //OR
           return RedirectToActionPermanent("Book", "Store" , new { id = bookId });

           // return new LocalRedirectResult($"store/book/{bookId}");
        } 
    }
}
