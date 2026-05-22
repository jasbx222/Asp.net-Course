using MyApi.Dto.stock;
using MyApp.Models;

namespace MyApi.Mapper.stock
{
    public static class StockMapper
    {
        public static StockDtos ToStockDtos(Stock stockModel)
        {
            return new StockDtos
            {
                Id = stockModel.Id,
                Symbol = stockModel.Symbol,
                CompanyName = stockModel.CompanyName,
                Price = stockModel.Price
            };
        }

        public static Stock ToCreateStockDtos(this CreateStockDto createStockDto)
        {
            return new Stock
            {
                Symbol = createStockDto.Symbol,
                CompanyName = createStockDto.CompanyName,
                Price = createStockDto.Price
            };
        }
        public static Stock ToUpdateStockDtos(this UpdateStockDto  updateStockDto)
        {
            return new Stock
            {
                Symbol = updateStockDto.Symbol,
                CompanyName = updateStockDto.CompanyName,
                Price = updateStockDto.Price
            };
        }
    }
}