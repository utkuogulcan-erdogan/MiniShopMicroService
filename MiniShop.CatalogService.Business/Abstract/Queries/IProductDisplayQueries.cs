using Business.Abstract.Repositories;
using Business.DTO_s;
using Domain.Entities;

namespace Business.Abstract.Queries;

public interface IProductDisplayQueries
{
    Task <IEnumerable<ProductDisplayDto>> GetAllProductsAsync();
    Task <ProductDisplayDto> GetProductByIdAsync(Guid id);
}