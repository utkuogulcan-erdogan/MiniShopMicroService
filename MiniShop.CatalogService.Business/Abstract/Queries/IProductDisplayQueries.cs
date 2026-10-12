using Business.DTO_s;

namespace Business.Abstract.Queries;

public interface IProductDisplayQueries
{
    Task <IEnumerable<ProductDisplayDto>> GetAllProductsAsync();
    Task <ProductDisplayDto> GetProductByIdAsync(Guid id);
}
