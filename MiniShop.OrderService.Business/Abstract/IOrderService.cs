using Domain.Entities;

namespace MiniShop.OrderService.Business.Abstract;

public interface IOrderService
{
    Task <IEnumerable<Order>> GetAllOrdersAsync();
    Task<Order> GetOrderByIdAsync(Guid id);
}