namespace MiniShop.OrderService.Business.DTO_s;

public class CreateOrderDto : IDto
{ 
    public List<CreateOrderItemDto> OrderItems { get; set; } 
}