namespace StocksAssignment.Models
{
    public class EarningsCalendar
    {
        public string? symbol { get; set; }
        public decimal? epsActual { get; set; }
        public decimal? epsEstimate { get; set; }
        public int? revenueActual { get; set; }
        public int? revenueEstimate { get; set; }
        public int? year { get; set; }
    }
}
