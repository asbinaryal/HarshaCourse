using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Hosting;
using StocksAssignment.ServiceContracts;

namespace StocksAssignment.Services
{
    public class FinnhubServices : IFinnhubServices
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        public FinnhubServices(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }
        public async Task<Dictionary<string, object>?> GetDatas(string symbol, DateOnly From, DateOnly To)
        {
           
            using (HttpClient client = _httpClientFactory.CreateClient())
            {
                HttpRequestMessage httprequestrequest = new HttpRequestMessage(){
                    // Convert DateOnly to Unix timestamp in seconds


                    //RequestUri=new Uri($"https://finnhub.io/api/v1/stock/candle?symbol={symbol}&resolution=D&from=" +
                    //   $"{From.ToString("yyyy-MM-dd")}&to={To.ToString("yyyy-MM-dd")}&token={_configuration["FinnhubToken"]}"), 
                    RequestUri = new Uri( $"https://finnhub.io/api/v1/calendar/earnings?from={From}&to={To}&token={_configuration["FinnhubToken"]}"),

                    Method = HttpMethod.Get
                };
                HttpResponseMessage httpResponseMessage = await client.SendAsync(httprequestrequest);
                Stream stream = httpResponseMessage.Content.ReadAsStream();
                StreamReader streamReader = new StreamReader(stream);
                string response = await streamReader.ReadToEndAsync();
                Dictionary<string, object>? responseDictionary = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(response);
                if (responseDictionary == null)
                {
                    throw new InvalidOperationException("No response from Finnhub API.");
                }
                if (responseDictionary.ContainsKey("error"))
                {
                    throw new InvalidOperationException($"Error from Finnhub API: {Convert.ToString(responseDictionary["error"])}");
                }
                return responseDictionary;
            }
        }
    }
}
