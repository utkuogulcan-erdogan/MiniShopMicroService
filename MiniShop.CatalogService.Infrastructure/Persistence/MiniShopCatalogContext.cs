using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class MiniShopCatalogContext : DbContext
{
    public MiniShopCatalogContext(DbContextOptions<MiniShopCatalogContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MiniShopCatalogContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
    
    public DbSet<Product> Products { get; set; }
}