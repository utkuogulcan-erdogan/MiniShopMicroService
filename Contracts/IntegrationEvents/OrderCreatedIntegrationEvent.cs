namespace Contracts.IntegrationEvents;

public record OrderCreatedIntegrationEvent
{
    public Guid OrderId { get; set; }
    public IReadOnlyCollection<OrderCreatedEventItem> OrderCreatedEventItems { get; set; }
    public string message { get; set; }
}