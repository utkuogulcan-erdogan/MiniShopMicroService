namespace MiniShop.CatalogService.Contracts.IntegrationEvents;

public class OrderCreatedEventItem
{
     public Guid ProductId { get; set; }
     public string ProductName { get; set; }
     public int Quantity { get; set; }
}