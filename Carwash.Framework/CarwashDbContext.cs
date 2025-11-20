using Carwash.Domain;
using Microsoft.EntityFrameworkCore;

namespace Carwash.Framework;

public class CarwashDbContext : DbContext
{
    public CarwashDbContext(DbContextOptions<CarwashDbContext> options) : base(options) { }

    public DbSet<WashRecord> WashRecords => Set<WashRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WashRecord>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
    }
}