namespace StocksApp.Models
{
    public class Stock
    {
        public string StockSymbol { get; set; }  // Stock symbol, e.g., "AAPL" for Apple Inc.
        public double CurrentPrice { get; set; }  // Current price of the stock
        public double lowestPrice { get; set; }  // Lowest price of the stock in the last 52 weeks
        public double highestPrice { get; set; }  // Highest price of the stock in the last 52 weeks
        public double openPrice { get; set; }  // Opening price of the stock
    }
}
