using Contracts.IntegrationEvents;
using MassTransit;
using MiniShop.OrderService.Business.Abstract.Services.InternalServices;
using MiniShop.OrderService.Business.DTO_s;

namespace Infrastructure.Messaging;

public class OrderStockResultConsumer : IConsumer<StockDecreasedIntegrationEvent>, IConsumer<StockDecreaseFailedIntegrationEvent>
{
    private readonly IOrderService _orderService;

    public OrderStockResultConsumer(IOrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task Consume(ConsumeContext<StockDecreasedIntegrationEvent> context)
    {
        UpdateOrderDto updateOrderDto = new UpdateOrderDto
        {
            OrderId = context.Message.OrderId,
            Status = "Confirmed"
        };
        await _orderService.UpdateOrderAsync(updateOrderDto);
    }

    public async Task Consume(ConsumeContext<StockDecreaseFailedIntegrationEvent> context)
    {
        UpdateOrderDto updateOrderDto = new UpdateOrderDto
        {
            OrderId = context.Message.OrderId,
            Status = "Failed"
        };
        await _orderService.UpdateOrderAsync(updateOrderDto);
    }
}