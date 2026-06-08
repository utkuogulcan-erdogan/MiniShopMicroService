using Domain.Entities;
using MiniShop.OrderService.Business.DTO_s;

namespace MiniShop.OrderService.Business.Abstract.Services.InternalServices;

public interface IOrderService
{
    Task <IEnumerable<OrderDisplayDto>> GetAllOrdersAsync();
    Task<Order> GetOrderByIdAsync(Guid id);
    Task CreateOrderAsync(CreateOrderDto request);
    Task DeleteOrderAsync(Guid id);
        // Task UpdateOrderAsync(Guid id, UpdateOrderDto request);
}