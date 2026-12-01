using Business.Abstract.Repositories;
using Contracts.IntegrationEvents;
using Domain.Entities;
using MiniShop.OrderService.Business.Abstract.Messaging;
using MiniShop.OrderService.Business.Abstract.Services.InternalServices;
using MiniShop.OrderService.Business.Abstract.Queries;
using MiniShop.OrderService.Business.Abstract.Services.ExternalServices;
using MiniShop.OrderService.Business.DTO_s;
using MiniShop.OrderService.Business.Exceptions;

namespace MiniShop.OrderService.Business.Concrete;

public class OrderManager : IOrderService
{
    IOrderRepository _orderRepository;
    IOrderDisplayQueries _orderDisplayQueries;
    ICatalogServiceClient _catalogServiceClient;
    IOrderEventPublisher _orderEventPublisher;
    
    public OrderManager(IOrderRepository orderRepository, IOrderDisplayQueries orderDisplayQueries, ICatalogServiceClient catalogServiceClient, IOrderEventPublisher orderEventPublisher)
    {
        _orderRepository = orderRepository;
        _orderDisplayQueries = orderDisplayQueries;
        _catalogServiceClient = catalogServiceClient;
        _orderEventPublisher = orderEventPublisher;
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
        if (request.OrderItems == null || !request.OrderItems.Any())
            throw new BadRequestException("Order must contain at least one item.");

        foreach (var item in request.OrderItems)
        {
            if (item.Quantity <= 0)
                throw new BadRequestException("Order item quantity must be greater than zero.");
        }

        var order = new Order
        {
            Id = Guid.NewGuid(),
        };

        foreach (var orderItem in request.OrderItems)
        {
            var product = await _catalogServiceClient.GetProductByIdAsync(orderItem.ProductId);
            if (product == null)
                throw new NotFoundException("Product not found: " + orderItem.ProductId);
            if(product.Stock < orderItem.Quantity)
                throw new BadRequestException($"Not enough stock for product {product.Name}. Available: {product.Stock}, Requested: {orderItem.Quantity}");
            
            
            var orderLine = new OrderLine
            {
                Id = Guid.NewGuid(),
                ProductName = product.Name,
                ProductId = product.Id,
                Quantity = orderItem.Quantity,
                UnitPrice = product.Price
            };
            order.OrderLines.Add(orderLine);
        }

        List<OrderCreatedEventItem> orderCreatedEventItemList = new List<OrderCreatedEventItem>();

        foreach (var orderLine in order.OrderLines)
        {
            var orderCreatedEventItem = new OrderCreatedEventItem
            {
                ProductId = orderLine.ProductId,
                ProductName = orderLine.ProductName,
                Quantity = orderLine.Quantity
            };
            orderCreatedEventItemList.Add(orderCreatedEventItem);
        }

        OrderCreatedIntegrationEvent orderCreatedIntegrationEvent = new OrderCreatedIntegrationEvent
        {
            OrderId = order.Id,
            OrderCreatedEventItems = orderCreatedEventItemList,
            message = "Order Created",
        };

        order.TotalPrice = order.OrderLines.Sum(ol => ol.Quantity * ol.UnitPrice);
        await _orderEventPublisher.PublishOrderCreatedAsync(orderCreatedIntegrationEvent);
        await _orderRepository.CreateAsync(order);

    }

    public async Task DeleteOrderAsync(Guid id)
    {
        Order order = await _orderRepository.GetByIdAsync(id);
        if(order == null)
            throw new NotFoundException("Order not found");
        
        await _orderRepository.DeleteAsync(id);
    }

    public async Task UpdateOrderAsync(UpdateOrderDto request)
    {
        Order order = await _orderRepository.GetByIdAsync(request.OrderId);
        if(order == null)
            throw new NotFoundException("Order not found");

        order.OrderStatus = request.Status;
        await _orderRepository.UpdateAsync(order);
    }
}
