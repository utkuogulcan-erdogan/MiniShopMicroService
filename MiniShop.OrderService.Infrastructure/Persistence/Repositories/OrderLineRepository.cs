using Business.Abstract.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.EntityFramework;
using MiniShop.OrderService.Infrastructure.Persistence;

namespace Infrastructure.Persistence.Repositories;

public class OrderLineRepository : EfEntityRepositoryBase<OrderLine, MiniShopOrderContext>, IOrderLineRepository
{
    public OrderLineRepository(MiniShopOrderContext dbContext) : base(dbContext)
    {
    }
}