using Microsoft.AspNetCore.Mvc;
using ModelValidationsExample.Models;

namespace ModelValidationsExample.Controllers
{
    public class ProductController : Controller
    {
        [Route("/Order")]
        [HttpPost]
        public IActionResult Index([FromForm] Order order)
        {
            if(ModelState.IsValid == false)
            {
                string error= string.Join("\n", ModelState.Values.SelectMany(value=>value.Errors)
                    .Select(err => err.ErrorMessage));

                return BadRequest(error);
            }
            decimal total=Convert.ToDecimal(order.Products.Sum(p=>p.Price * p.Quantity));
            if(Convert.ToDecimal(order.InvoicePrice) != total)
            {
                return BadRequest("InvoicePrice doesn't match with the total cost of the specified products in the order.");
            }
            order.OrderNo = Guid.NewGuid();
            return Ok(order);

           
        }
    }
}