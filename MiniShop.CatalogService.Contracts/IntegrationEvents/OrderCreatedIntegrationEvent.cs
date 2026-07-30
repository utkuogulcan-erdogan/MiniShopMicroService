namespace MiniShop.CatalogService.Contracts.IntegrationEvents;

public record OrderCreatedIntegrationEvent
{
    public IReadOnlyCollection<OrderCreatedEventItem> OrderCreatedEventItems { get; set; }
    public string message { get; set; }
}