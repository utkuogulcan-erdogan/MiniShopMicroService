namespace MiniShop.OrderService.Business.DTO_s;

public class OrderItemDisplayDto : IDto
{
    public Guid Id { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}