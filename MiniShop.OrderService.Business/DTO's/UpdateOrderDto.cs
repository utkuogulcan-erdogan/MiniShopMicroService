namespace MiniShop.OrderService.Business.DTO_s;

public class UpdateOrderDto
{
    public Guid OrderId { get; set; }
    public string Status { get; set; }
}