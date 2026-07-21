using Microsoft.EntityFrameworkCore;
using MyApp.Api.Models;

namespace MyApp.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed a couple of sample rows so the app has data to show immediately
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Widget", Price = 9.99m, Stock = 100 },
            new Product { Id = 2, Name = "Gadget", Price = 19.99m, Stock = 50 }
        );
    }
}
