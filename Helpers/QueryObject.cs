namespace MyApi.Helpers
{
    public class QueryObject
    {


        public string? CompanyName { get; set; }
        public string? Symbol { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;



    }
}