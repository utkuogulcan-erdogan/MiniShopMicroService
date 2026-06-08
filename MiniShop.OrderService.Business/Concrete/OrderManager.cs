using Business.Abstract.Repositories;
using Domain.Entities;
using MiniShop.OrderService.Business.Abstract.Services.InternalServices;
using MiniShop.OrderService.Business.Abstract.Queries;
using MiniShop.OrderService.Business.Abstract.Services.ExternalServices;
using MiniShop.OrderService.Business.DTO_s;

namespace MiniShop.OrderService.Business.Concrete;

public class OrderManager : IOrderService
{
    IOrderRepository _orderRepository;
    IOrderDisplayQueries _orderDisplayQueries;
    ICatalogServiceClient _catalogServiceClient;
    
    public OrderManager(IOrderRepository orderRepository, IOrderDisplayQueries orderDisplayQueries, ICatalogServiceClient catalogServiceClient)
    {
        _orderRepository = orderRepository;
        _orderDisplayQueries = orderDisplayQueries;
        _catalogServiceClient = catalogServiceClient;
    }
    
    public async Task<IEnumerable<OrderDisplayDto>> GetAllOrdersAsync()
    {
        return await _orderDisplayQueries.GetAllOrdersAsync();
    }

    public async Task<Order> GetOrderByIdAsync(Guid id)
    {
        return await _orderRepository.GetByIdAsync(id);
    }
    
    public async Task CreateOrderAsync(CreateOrderDto request)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
        };

        foreach (var orderItem in request.OrderItems)
        {
            var product = await _catalogServiceClient.GetProductByIdAsync(orderItem.ProductId);
            if (product == null)
                throw new Exception($"Product with ID {orderItem.ProductId} not found.");
            
            var orderLine = new OrderLine
            {
                Id = Guid.NewGuid(),
                ProductName = product.Name,
                Quantity = orderItem.Quantity,
                UnitPrice = product.Price
            };
            
            order.OrderLines.Add(orderLine);
        }
        
        order.TotalPrice = order.OrderLines.Sum(ol => ol.Quantity * ol.UnitPrice);

        await _orderRepository.CreateAsync(order);

    }
}