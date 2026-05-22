using System.ComponentModel.DataAnnotations;

namespace MyApi.Dto.stock
{
    public class UpdateStockDto 
    {
        //make it sometimes required

[Required]

        public string Symbol { get; set; } =string.Empty;
        public string CompanyName { get; set; } =string.Empty;

        public decimal Price { get; set; }
    }
}