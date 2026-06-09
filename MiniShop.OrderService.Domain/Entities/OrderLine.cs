namespace Domain.Entities;

public class OrderLine : IEntity
{
    public Guid Id { get; set; }
    public string ProductName { get; set; }
    public Guid ProductId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public Guid OrderId { get; set; } 
    public Order Order { get; set; }
}