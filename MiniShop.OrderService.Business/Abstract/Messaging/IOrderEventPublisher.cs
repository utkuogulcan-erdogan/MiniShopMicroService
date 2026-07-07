using MiniShop.OrderService.Contracts.IntegrationEvents;

namespace MiniShop.OrderService.Business.Abstract.Messaging;

public interface IOrderEventPublisher
{
    Task PublishOrderCreatedAsync(OrderCreatedIntegrationEvent orderCreatedIntegrationEvent, CancellationToken cancellationToken = default);
}