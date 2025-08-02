namespace StocksAssignment.ServiceContracts
{
    public interface IFinnhubServices
    {
        Task<Dictionary<string, object>?> GetDatas(string symbol, DateOnly From, DateOnly To);
    }
}
