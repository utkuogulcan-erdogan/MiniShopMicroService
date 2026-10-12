using Domain.Entities;

namespace Business.Abstract.Repositories;

public interface IProductRepository : IEntityRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids);
    Task UpdateRangeAsync(IEnumerable<Product> products);
}
