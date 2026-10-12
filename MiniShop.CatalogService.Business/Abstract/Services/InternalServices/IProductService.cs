using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Business.DTO_s;
using Contracts.IntegrationEvents;
using Domain.Entities;

namespace Business.Abstract.Services.InternalServices;

public interface IProductService
{
    Task <IEnumerable<ProductDisplayDto>> GetAllProductsAsync();
    Task<ProductDisplayDto> GetProductByIdAsync(Guid id);
    Task CreateProductAsync(CreateProductDto createProductDto);
    Task DeleteProductAsync(Guid id);
    Task UpdateProductAsync(Guid id, UpdateProductDto updateProductDto);
    Task DecreaseStockAsync(Guid productId, DecreaseProductStockDto decreaseProductStockDto);
    Task DecreaseStockForOrderAsync(OrderCreatedIntegrationEvent orderCreatedIntegrationEvent);
}