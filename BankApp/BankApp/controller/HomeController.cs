using Microsoft.AspNetCore.Mvc;

namespace BankApp.controller
{
    public class HomeController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            int Code = Convert.ToInt32(HttpContext.Response.StatusCode);
            return Content($"Welcome to the Best bank with code:{Code}");
        }
        [Route("/account-details")]
        public IActionResult AccountList()
        {
            Account acc = new Account
            {
                AccountNumber = 1001,
                AccountHolderName = "John Doe",
                CurrentBalance = 1000
            };
            return Json(acc);
        }
        [Route("account-statement")]
        public IActionResult accountStatement()
        {
            return File("/Application.pdf", "application/pdf");

        }
        [Route("get-current-balance/{account-number:int}")]
        public IActionResult GetCurrentBalance(int accountNumber)
        {
            accountNumber = 1001;

            int currentBalance = 1000;
            return Content($"The current balance for account number {accountNumber} is {currentBalance}");
        }

        [Route("get-balance/{account-number:int ?}")]

        public IActionResult GetBalance()
        {
            if (!Request.RouteValues.ContainsKey("account-number") ||
        string.IsNullOrEmpty(Convert.ToString(Request.RouteValues["account-number"])))
            {
                return BadRequest("Account number is required.");
            }
            return Content($"The current balance for account number is 1000");

        }


    }
}
