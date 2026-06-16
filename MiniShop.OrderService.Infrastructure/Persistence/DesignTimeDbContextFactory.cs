using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MiniShop.OrderService.Infrastructure.Persistence;

public class DesignTimeDbContextFactory :  IDesignTimeDbContextFactory<MiniShopOrderContext>
{
    public MiniShopOrderContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MiniShopOrderContext>();
        optionsBuilder.UseSqlServer("Server=localhost,1433;Database=MiniShopOrderDb;User Id=sa;Password=MiniShop_12345!;TrustServerCertificate=True;");

        return new MiniShopOrderContext(optionsBuilder.Options);
    }
}