using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace TechRepairSystem.Infrastructure.Persistence
{
    public class TechRepairSystemDbContextFactory : IDesignTimeDbContextFactory<TechRepairSystemDbContext>
    {
        public TechRepairSystemDbContext CreateDbContext(string[] args)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "..", "TechRepairSystem.API"))
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<TechRepairSystemDbContext>();
            optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

            return new TechRepairSystemDbContext(optionsBuilder.Options);
        }
    }
}
