namespace Contracts.IntegrationEvents;

public record StockDecreaseFailedIntegrationEvent
{
    public Guid OrderId { get; init; }
    public string Reason { get; init; }
}