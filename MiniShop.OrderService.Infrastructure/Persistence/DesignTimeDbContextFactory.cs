using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MiniShop.OrderService.Infrastructure.Persistence;

public class DesignTimeDbContextFactory :  IDesignTimeDbContextFactory<MiniShopOrderContext>
{
    public MiniShopOrderContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MiniShopOrderContext>();
        optionsBuilder.UseSqlServer("Server=A00181178;Database=MiniShopOrder;Trusted_Connection=true;TrustServerCertificate=True");

        return new MiniShopOrderContext(optionsBuilder.Options);
    }
}