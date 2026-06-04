namespace Business.DTO_s;

public class ProductDisplayDto : IDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime Created { get; set; }
}