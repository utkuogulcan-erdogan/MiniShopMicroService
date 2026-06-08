namespace MiniShop.OrderService.Business.DTO_s;

public class CreateOrderItemDto : IDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}