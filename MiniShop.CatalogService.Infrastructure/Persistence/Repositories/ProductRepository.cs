using Business.Abstract.Queries;
using Business.Abstract.Repositories;
using Business.DTO_s;
using Domain.Entities;
using Infrastructure.Persistence.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class ProductRepository : EfEntityRepositoryBase<Product, MiniShopCatalogContext>, IProductRepository,
    IProductDisplayQueries
{
    public ProductRepository(MiniShopCatalogContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<ProductDisplayDto>> GetAllProductsAsync()
    {
        return await _context.Products.Select(
            p => new ProductDisplayDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).ToListAsync();
    }

    public async Task<ProductDisplayDto> GetProductByIdAsync(Guid id)
    {
        return await _context.Products.Where(p => p.Id == id).Select(
            p => new ProductDisplayDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            }).FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Product>> GetProductsByIdsAsync(IEnumerable<Guid> ids)
    {
        return await _context.Products.Where(p => ids.Contains(p.Id)).ToListAsync();
    }

    public async Task UpdateRangeAsync(IEnumerable<Product> products)
    {
        _context.Products.UpdateRange(products);
        await _context.SaveChangesAsync();
    }
}
