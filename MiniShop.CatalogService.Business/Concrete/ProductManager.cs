using Business.Abstract.Messaging;
using Business.Abstract.Queries;
using Business.Abstract.Repositories;
using Business.Abstract.Services.InternalServices;
using Business.DTO_s;
using Business.Exceptions;
using Contracts.IntegrationEvents;
using Domain.Entities;

namespace Business.Concrete;

public class ProductManager : IProductService
{
    IProductRepository _productRepository;
    IStockEventPublisher _stockEventPublisher;
    private IProductDisplayQueries _productDisplayQueries;

    public ProductManager(IProductRepository productRepository, IProductDisplayQueries productDisplayQueries, IStockEventPublisher stockEventPublisher)
    {
        _productRepository = productRepository;
        _productDisplayQueries = productDisplayQueries;
        _stockEventPublisher = stockEventPublisher;
    }

    public async Task<IEnumerable<ProductDisplayDto>> GetAllProductsAsync()
    {
        return await _productDisplayQueries.GetAllProductsAsync();
    }

    public async Task<ProductDisplayDto> GetProductByIdAsync(Guid id)
    {
        return await _productDisplayQueries.GetProductByIdAsync(id);
    }

    public async Task CreateProductAsync(CreateProductDto createProductDto)
    {
        if (string.IsNullOrWhiteSpace(createProductDto.Name))
            throw new BadRequestException("Product name cannot be empty.");
        if (createProductDto.Price <= 0)
            throw new BadRequestException("Product price must be greater than zero.");
        if (createProductDto.Stock < 0)
            throw new BadRequestException("Product stock cannot be negative.");

        var product = new Product
        {
            Name = createProductDto.Name,
            Price = createProductDto.Price,
            Stock = createProductDto.Stock
        };

        await _productRepository.CreateAsync(product);
    }

    public async Task DeleteProductAsync(Guid id)
    {
        Product product = await _productRepository.GetByIdAsync(id);
        if(product == null)
            throw new NotFoundException("Product not found");
        
        await _productRepository.DeleteAsync(id);
    }

    public async Task UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
    {
        if (updateProductDto.Price.HasValue && updateProductDto.Price.Value <= 0)
            throw new BadRequestException("Product price must be greater than zero.");
        if (updateProductDto.Stock.HasValue && updateProductDto.Stock.Value < 0)
            throw new BadRequestException("Product stock cannot be negative.");

        Product product = await _productRepository.GetByIdAsync(id);
        if(product == null)
            throw new NotFoundException("Product not found");
        
        if(!string.IsNullOrWhiteSpace(updateProductDto.Name))
            product.Name = updateProductDto.Name;
        if(updateProductDto.Price.HasValue)
            product.Price = updateProductDto.Price.Value;
        if(updateProductDto.Stock.HasValue)
            product.Stock = updateProductDto.Stock.Value;
        
        await _productRepository.UpdateAsync(product);
    }

    public async Task DecreaseStockAsync(Guid productId, DecreaseProductStockDto decreaseProductStockDto)
    {
        Product product = await _productRepository.GetByIdAsync(productId);
        if (product == null)
            throw new NotFoundException("Product not found");
        if (product.Stock < decreaseProductStockDto.Quantity)
            throw new BadRequestException($"Not enough stock for product {product.Name}. Available: {product.Stock}, Requested: {decreaseProductStockDto.Quantity}");
        product.Stock -= decreaseProductStockDto.Quantity;
        await _productRepository.UpdateAsync(product);
    }

    public async Task DecreaseStockForOrderAsync(OrderCreatedIntegrationEvent orderCreatedIntegrationEvent)
    {
        var requestedProducts = orderCreatedIntegrationEvent
            .OrderCreatedEventItems
            .GroupBy(product => product.ProductId)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(product => product.Quantity)
            );

        var products = await _productRepository.GetProductsByIdsAsync(requestedProducts.Keys);
        var productsById = products.ToDictionary(product => product.Id);

        foreach (var requestedProduct in requestedProducts)
        {
            if (!productsById.TryGetValue(requestedProduct.Key, out var product))
            {
                // throw new NotFoundException($"Product not found: {requestedProduct.Key}");
                StockDecreaseFailedIntegrationEvent stockDecreaseFailedIntegrationEvent = new StockDecreaseFailedIntegrationEvent
                {
                    OrderId = orderCreatedIntegrationEvent.OrderId,
                    Reason = $"Product not found: {requestedProduct.Key}"
                };
                await _stockEventPublisher.DecreaseStockForOrderFailedAsync(stockDecreaseFailedIntegrationEvent);
                return;
            }


            if (product.Stock < requestedProduct.Value)
            {
                // throw new BadRequestException($"Not enough stock for product {product.Name}. Available: {product.Stock}, Requested: {requestedProduct.Value}");
                StockDecreaseFailedIntegrationEvent stockDecreaseFailedIntegrationEvent = new StockDecreaseFailedIntegrationEvent
                {
                    OrderId = orderCreatedIntegrationEvent.OrderId,
                    Reason = $"Not enough stock for product {product.Name}. Available: {product.Stock}, Requested: {requestedProduct.Value}"
                };
                await _stockEventPublisher.DecreaseStockForOrderFailedAsync(stockDecreaseFailedIntegrationEvent);
                return;
            }
        }

        foreach (var requestedProduct in requestedProducts)
            productsById[requestedProduct.Key].Stock -= requestedProduct.Value;

        await _productRepository.UpdateRangeAsync(productsById.Values);
        await _stockEventPublisher.DecreaseStockForOrderAsync(new StockDecreasedIntegrationEvent
        {
            OrderId = orderCreatedIntegrationEvent.OrderId,
        });
    }
}
