using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Persistence.EntityFramework;
using MiniShop.OrderService.Infrastructure.Persistence;

namespace Infrastructure.Persistence.Repositories;

public class OrderLineRepository : EfEntityRepositoryBase<OrderLine, MiniShopOrderContext>, IOrderLineRepository
{
    public OrderLineRepository(MiniShopOrderContext dbContext) : base(dbContext)
    {
    }
}