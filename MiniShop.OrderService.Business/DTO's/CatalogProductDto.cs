namespace MiniShop.OrderService.Business.DTO_s;

public class CatalogProductDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}