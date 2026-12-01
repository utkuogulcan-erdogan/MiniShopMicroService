using Contracts.IntegrationEvents;

namespace Business.Abstract.Messaging;

public interface IStockEventPublisher
{
     Task DecreaseStockForOrderAsync(StockDecreasedIntegrationEvent stockDecreasedIntegrationEvent);
     Task DecreaseStockForOrderFailedAsync(StockDecreaseFailedIntegrationEvent stockDecreaseFailedIntegrationEvent);
}