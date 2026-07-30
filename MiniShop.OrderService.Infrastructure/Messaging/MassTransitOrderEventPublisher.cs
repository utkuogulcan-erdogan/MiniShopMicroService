using MassTransit;
using MiniShop.OrderService.Business.Abstract.Messaging;

namespace Infrastructure.Messaging;

public class MassTransitOrderEventPublisher : IOrderEventPublisher
{
    private readonly IBus _bus;
    
    public MassTransitOrderEventPublisher(IBus bus)
    {
        _bus = bus;
    }

    public async Task PublishOrderCreatedAsync(Contracts.IntegrationEvents.OrderCreatedIntegrationEvent orderCreatedIntegrationEvent,
        CancellationToken cancellationToken = default)
    {
        await _bus.Publish(orderCreatedIntegrationEvent, cancellationToken);
    }
}