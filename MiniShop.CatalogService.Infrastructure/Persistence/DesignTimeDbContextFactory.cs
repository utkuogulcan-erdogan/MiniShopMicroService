using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MiniShopCatalogContext>
{
    public MiniShopCatalogContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MiniShopCatalogContext>();
        optionsBuilder.UseSqlServer("Server=A00181178;Database=MiniShopCatalog;Trusted_Connection=true;TrustServerCertificate=True");

        return new MiniShopCatalogContext(optionsBuilder.Options);
    }
}

