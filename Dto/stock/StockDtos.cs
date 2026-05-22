namespace MyApi.Dto.stock
{
    public class StockDtos
    {
        


        public int Id { get; set; }
        public string Symbol { get; set; } =string.Empty;
        public string CompanyName { get; set; } =string.Empty;

        
        public decimal Price { get; set; }

    }
}