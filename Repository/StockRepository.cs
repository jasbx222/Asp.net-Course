using Hangfire;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Helpers;
using MyApi.Interfaces;
using MyApp.Models;

namespace MyApi.Repository
{
    public class StockRepository : IStockRepository
    {

        private readonly ApplicationContextDB applicationContextDB;
        public StockRepository(ApplicationContextDB applicationContextDB)
        {
            this.applicationContextDB = applicationContextDB;
        }
        public Task<List<Stock>> GetAllStocksAsync(
            QueryObject queryObject
        )
        {

            var query = applicationContextDB.Stocks.AsQueryable();

            if (!string.IsNullOrEmpty(queryObject.CompanyName))
            {
                query = query.Where(s => s.CompanyName.Contains(queryObject.CompanyName));
            }
            if (!string.IsNullOrEmpty(queryObject.Symbol))
            {
                query = query.Where(s => s.Symbol.Contains(queryObject.Symbol));
            }

            if (!string.IsNullOrEmpty(queryObject.SortBy))
            {
                if (queryObject.SortBy.Equals("CompanyName", StringComparison.OrdinalIgnoreCase))
                {
                    query = queryObject.SortDescending ? query.OrderByDescending(s => s.CompanyName) : query.OrderBy(s => s.CompanyName);
                }
                else if (queryObject.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    query = queryObject.SortDescending ? query.OrderByDescending(s => s.Symbol) : query.OrderBy(s => s.Symbol);
                }

            }
            // Pagination
            // using take and skip 

            query = query.Skip((queryObject.Page - 1) * queryObject.PageSize).Take(queryObject.PageSize);


            return query.ToListAsync();

        }

        public Task<Stock?> GetByIdAsync(int id)
        {
            return applicationContextDB.Stocks.FirstOrDefaultAsync(s => s.Id == id);
        }



        public async Task CreateAsync(Stock stock)
        {
            applicationContextDB.Stocks.Add(stock);
            await applicationContextDB.SaveChangesAsync();
        }



        public async Task UpdateAsync(Stock stock)
        {
            applicationContextDB.Stocks.Update(stock);
            await applicationContextDB.SaveChangesAsync();
        }


        public async Task DeleteAsync(Stock stock)
        {

            applicationContextDB.Stocks.Remove(stock);
            await applicationContextDB.SaveChangesAsync();
        }



    }
}