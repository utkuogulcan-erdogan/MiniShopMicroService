using Domain.Entities;
using Domain.Repositories;
using MiniShop.OrderService.Business.Abstract;

namespace MiniShop.OrderService.Business.Concrete;

public class OrderManager : IOrderService
{
    IOrderRepository _orderRepository;
    
    public OrderManager(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }
    
    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllAsync();
    }

    public async Task<Order> GetOrderByIdAsync(Guid id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }
}