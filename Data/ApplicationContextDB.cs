using MyApi.Models;
using Microsoft.EntityFrameworkCore;
using MyApp.Models;
namespace MyApi.Data

{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class ApplicationContextDB : IdentityDbContext<User>
    {
        public ApplicationContextDB(DbContextOptions<ApplicationContextDB> options)
            : base(options)
        {
            }

        public DbSet<Stock> Stocks { get; set; }
        public DbSet<Comment> Comments { get; set; }

        // relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
    base.OnModelCreating(modelBuilder);

// //add role identity
// modelBuilder.Entity<IdentityRole>().HasData(
//     new IdentityRole {Id = "admin", Name = "Admin", NormalizedName = "ADMIN" },
//     new IdentityRole {Id = "user", Name = "User", NormalizedName = "USER" }
// );


        }

    }
    
}