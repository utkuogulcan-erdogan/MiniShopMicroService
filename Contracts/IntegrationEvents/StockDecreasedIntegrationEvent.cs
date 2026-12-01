namespace Contracts.IntegrationEvents;

public record StockDecreasedIntegrationEvent
{
    public Guid OrderId { get; init; }
}