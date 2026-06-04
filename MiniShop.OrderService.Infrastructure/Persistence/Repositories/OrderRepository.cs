using Business.Abstract.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.EntityFramework;
using MiniShop.OrderService.Infrastructure.Persistence;

namespace Infrastructure.Persistence.Repositories;

public class OrderRepository : EfEntityRepositoryBase<Order,MiniShopOrderContext>,IOrderRepository
{
    public OrderRepository(MiniShopOrderContext dbContext) : base(dbContext)
    {
    }
}