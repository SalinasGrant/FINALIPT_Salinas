using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json; // Add this using
using Microsoft.Extensions.FileProviders; // Add this using
using Microsoft.Extensions.Configuration.EnvironmentVariables; // Add this using

namespace Carwash.Framework;

public sealed class CarwashDbContextFactory : IDesignTimeDbContextFactory<CarwashDbContext>
{
    public CarwashDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var cs = configuration.GetConnectionString("DefaultConnection")
                 ?? Environment.GetEnvironmentVariable("CARWASH_CONNECTION_STRING")
                 ?? "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Carwash;Integrated Security=True;Trust Server Certificate=True";

        var options = new DbContextOptionsBuilder<CarwashDbContext>()
            .UseSqlServer(cs)
            .Options;

        return new CarwashDbContext(options);
    }
}