using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Infrastructure.Persistence;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MiniShopCatalogContext>
{
    public MiniShopCatalogContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MiniShopCatalogContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=MiniShopCatalogDb;User Id=sa;Password=MiniShop_12345!;TrustServerCertificate=True;");

        return new MiniShopCatalogContext(optionsBuilder.Options);
    }
}

