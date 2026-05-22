using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models
{
    public class Stock
    {

        //parent class
        

            public int Id { get; set; }
        [Required]
        [StringLength(10, MinimumLength = 1, ErrorMessage = "Symbol must be between 1 and 10 characters.")]
        public string Symbol { get; set; } =string.Empty;
        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Company Name must be between 1 and 100 characters.")]
        public string CompanyName { get; set; } =string.Empty;

        [Required]
        [Column(TypeName= "decimal(18,2)")]
        
        public decimal Price { get; set; }

        // relationships
        public List<Comment> Comments { get; set; } = new List<Comment>();


        


        

    }
}