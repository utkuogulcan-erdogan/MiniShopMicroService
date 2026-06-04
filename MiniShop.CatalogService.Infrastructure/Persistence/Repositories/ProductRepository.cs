using Business.Abstract.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.EntityFramework;

namespace Infrastructure.Persistence.Repositories;

public class ProductRepository : EfEntityRepositoryBase<Product, MiniShopCatalogContext>,IProductRepository
{
public ProductRepository(MiniShopCatalogContext dbContext) : base(dbContext)
{
}
}