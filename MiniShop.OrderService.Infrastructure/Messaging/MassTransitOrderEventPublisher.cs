using MassTransit;
using MiniShop.OrderService.Business.Abstract.Messaging;
using MiniShop.OrderService.Business.DTO_s;
using MiniShop.OrderService.Contracts.IntegrationEvents;

namespace Infrastructure.Messaging;

public class MassTransitOrderEventPublisher : IOrderEventPublisher
{
    private readonly IBus _bus;
    
    public MassTransitOrderEventPublisher(IBus bus)
    {
        _bus = bus;
    }
    
    public async Task PublishOrderCreatedAsync(OrderCreatedIntegrationEvent orderCreatedIntegrationEvent,
        CancellationToken cancellationToken = default)
    {
        await _bus.Publish(orderCreatedIntegrationEvent, cancellationToken);
    }
}