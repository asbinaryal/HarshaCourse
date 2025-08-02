using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StocksAssignment.Models;
using StocksAssignment.Services;

namespace StocksAssignment.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinnhubServices _finnhubService;
        private readonly IOptions<DataOptions> _Options;

        public HomeController(FinnhubServices myService, IOptions<DataOptions> Options)
        {
            _finnhubService = myService;
            _Options = Options;
        }

        [Route("/")]
        public async Task<IActionResult> Index() // Added 'async' and 'Task' to fix await usage
        {
            if (_Options.Value.Symbol == null) // Fixed property name casing to match 'Symbol'
            {
                _Options.Value.Symbol = "AAPL"; // Default stock symbol if not configured
                _Options.Value.From = new DateOnly(2025, 2, 1); // Default stock symbol if not configured
                _Options.Value.To = new DateOnly(2025,03,10); // Default stock symbol if not configured
            }
                     Dictionary<string, object>? responseDictionary = await _finnhubService.GetDatas(
                    _Options.Value.Symbol,
                    _Options.Value.From ?? DateOnly.FromDateTime(DateTime.Now.AddMonths(-1)),
                    _Options.Value.To ?? DateOnly.FromDateTime(DateTime.Now)
                );

            EarningsCalendar stock = new EarningsCalendar

            {
                symbol = _Options.Value.Symbol,
                epsEstimate = Convert.ToDecimal(responseDictionary["revenueEstimate"].ToString()),
                revenueActual = Convert.ToInt32(responseDictionary["revenueActual"].ToString()),
                //revenueEstimate = Convert.ToInt32(responseDictionary["revenueEstimate"].ToString()),
                year = Convert.ToInt32(responseDictionary["year"].ToString())
            };

            return View(stock);
        }
    }
}
