using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StocksApp.Models;
using StocksApp.Services;
using System.Threading.Tasks;

namespace StocksApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FinnhubService _finnhubService;
        private readonly IOptions<TradingOptions> _tradingOptions;

        public HomeController(FinnhubService myService, IOptions<TradingOptions> tradingOptions )
        {
            _finnhubService = myService;
            _tradingOptions = tradingOptions;
        }
        [Route("/")]
        public async Task<IActionResult> Index()
        {

            if(_tradingOptions.Value.DefaultStockSymbol==null)
            {
                _tradingOptions.Value.DefaultStockSymbol = "MSFT"; // Default stock symbol if not configured
            }

            Dictionary<string,object>? responseDictionary= await _finnhubService.GetStockPriceQuote(_tradingOptions.Value.DefaultStockSymbol); // Call the method synchronously for demonstration purposes

            Stock stock = new Stock
            {
                StockSymbol = _tradingOptions.Value.DefaultStockSymbol,
                CurrentPrice = Convert.ToDouble(responseDictionary["c"].ToString()),
                lowestPrice = Convert.ToDouble(responseDictionary["l"].ToString()),
                highestPrice = Convert.ToDouble(responseDictionary["h"].ToString()),
                openPrice = Convert.ToDouble(responseDictionary["o"].ToString())
            };
            return View(stock);
        }
    }
}
