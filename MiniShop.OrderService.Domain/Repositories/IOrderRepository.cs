using Domain.Entities;
using MiniShop.OrderService.Domain.Repositories;

namespace Domain.Repositories;

public interface IOrderRepository : IEntityRepository<Order>
{
    
}