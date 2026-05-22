using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MyApi.Data;

namespace MyApi.Data
{
    public class ApplicationContextDBFactory : IDesignTimeDbContextFactory<ApplicationContextDB>
    {
        public ApplicationContextDB CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationContextDB>();

            optionsBuilder.UseSqlServer(
                "Server=.;Database=MyApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new ApplicationContextDB(optionsBuilder.Options);
        }
    }
}