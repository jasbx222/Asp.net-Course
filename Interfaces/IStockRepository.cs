using MyApi.Helpers;
using MyApp.Models;

namespace MyApi.Interfaces
{
    public interface IStockRepository 

{
    Task<List<Stock>> GetAllStocksAsync(QueryObject queryObject);
    Task<Stock?> GetByIdAsync(int id);
    Task CreateAsync(Stock stock);
    Task UpdateAsync(Stock stock);
    Task DeleteAsync(Stock stock);
}
}