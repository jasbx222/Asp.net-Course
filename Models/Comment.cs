using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace MyApp.Models
{
    [Index(nameof(Title))]
    public class Comment
    {
        //child class
      
    public int Id  {get;set;}

     [Required]
     [StringLength(100, MinimumLength = 5, ErrorMessage = "Title must be between 5 and 100 characters.")]
    public string Title { get; set; } =string.Empty;
        [Required]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Content must be between 10 and 500 characters.")]
    public string Content { get; set; } =string.Empty;



    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // relationships
    public int StockId { get; set; }
    public Stock Stock { get; set; } = new Stock();
    }
}