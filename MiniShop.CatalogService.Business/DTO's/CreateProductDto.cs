namespace Business.DTO_s;

public class CreateProductDto : IDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}