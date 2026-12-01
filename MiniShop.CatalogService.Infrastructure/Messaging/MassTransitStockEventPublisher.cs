using Business.Abstract.Messaging;
using Contracts.IntegrationEvents;
using MassTransit;

namespace Infrastructure.Messaging;

public class MassTransitStockEventPublisher : IStockEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitStockEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task DecreaseStockForOrderAsync(StockDecreasedIntegrationEvent stockDecreasedIntegrationEvent)
    {
        await _publishEndpoint.Publish(stockDecreasedIntegrationEvent);
    }

    public async Task DecreaseStockForOrderFailedAsync(StockDecreaseFailedIntegrationEvent stockDecreaseFailedIntegrationEvent)
    {
        await _publishEndpoint.Publish(stockDecreaseFailedIntegrationEvent);
    }
}