using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApp.Models;
using MyApi.Mapper.stock;
using MyApi.Dto.stock;
using MyApi.Interfaces;
using Hangfire;
using MyApi.Helpers;

namespace MyApi.Controller.stock
{

    [ApiController]
    [Route("api/stocks")]
    public class StockController : ControllerBase
    {

        private readonly IStockRepository StockRepository;



        public StockController(IStockRepository stockRepository)
        {

            this.StockRepository = stockRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] QueryObject queryObject)
        {
           
            var stocks = await StockRepository.GetAllStocksAsync(
                queryObject
            );
            return Ok(
                stocks.Select(s => StockMapper.ToStockDtos(s))
            );
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var stock = await StockRepository.GetByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(StockMapper.ToStockDtos(stock));
        }



        [HttpPost]

        public async Task<IActionResult> Post([FromBody] CreateStockDto createStockDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var stock = createStockDto.ToCreateStockDtos();
            await StockRepository.CreateAsync(stock);
            return Ok("Stock created successfully");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] int id, [FromBody] UpdateStockDto
            updateStockDto)
        {
            var stock = await StockRepository.GetByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            stock.Symbol = updateStockDto.Symbol;
            stock.CompanyName = updateStockDto.CompanyName;
            stock.Price = updateStockDto.Price;

            await StockRepository.UpdateAsync(stock);

            return Ok("Stock updated successfully");
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var stock = await StockRepository.GetByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            await StockRepository.DeleteAsync(stock);
            return Ok("Stock deleted successfully");
        }



        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments([FromRoute] int id)
        {
            var stock = await StockRepository.GetByIdAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock.Comments);
        }

    }
}