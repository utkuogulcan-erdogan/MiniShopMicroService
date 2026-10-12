using MassTransit;
using MiniShop.OrderService.Business.Abstract.Messaging;

namespace Infrastructure.Messaging;

public class MassTransitOrderEventPublisher : IOrderEventPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitOrderEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishOrderCreatedAsync(Contracts.IntegrationEvents.OrderCreatedIntegrationEvent orderCreatedIntegrationEvent,
        CancellationToken cancellationToken = default)
    {
        await _publishEndpoint.Publish(orderCreatedIntegrationEvent, cancellationToken);
    }
}