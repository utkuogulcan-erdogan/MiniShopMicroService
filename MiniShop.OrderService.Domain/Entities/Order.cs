namespace Domain.Entities;

public class Order : IEntity
{
    public Guid Id { get; set; }
    public decimal TotalPrice { get; set; }
    public ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    public string OrderStatus { get; set; } = "Pending";
}