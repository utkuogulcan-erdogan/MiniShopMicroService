namespace Business.DTO_s;

public class UpdateProductDto : IDto
{
    public string Name { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
}