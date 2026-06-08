using Business.Abstract.Queries;
using Business.Abstract.Repositories;
using Business.Abstract.Services.InternalServices;
using Business.DTO_s;
using Domain.Entities;

namespace Business.Concrete;

public class ProductManager : IProductService
{
    IProductRepository _productRepository;
    private IProductDisplayQueries _productDisplayQueries;

    public ProductManager(IProductRepository productRepository, IProductDisplayQueries productDisplayQueries)
    {
        _productRepository = productRepository;
        _productDisplayQueries = productDisplayQueries;
    }

    public async Task<IEnumerable<ProductDisplayDto>> GetAllProductsAsync()
    {
        return await _productDisplayQueries.GetAllProductsAsync();
    }

    public async Task<Product> GetProductByIdAsync(Guid id)
    {
        return await _productRepository.GetByIdAsync(id);
    }
} 