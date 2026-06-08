namespace MiniShop.OrderService.Business.DTO_s;

public class OrderDisplayDto : IDto
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public IEnumerable<OrderItemDisplayDto> OrderItems { get; set; }
}