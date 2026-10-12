using Business.Abstract.Services.InternalServices;
using Business.DTO_s;
using Contracts.IntegrationEvents;
using MassTransit;

namespace Infrastructure.Messaging;

public class OrderCreatedEventConsumer : IConsumer<OrderCreatedIntegrationEvent>
{
    private readonly IProductService _productService;
    public OrderCreatedEventConsumer(IProductService productService)
    {
        _productService = productService;
    }
    public async Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        await _productService.DecreaseStockForOrderAsync(context.Message);
    }
}
