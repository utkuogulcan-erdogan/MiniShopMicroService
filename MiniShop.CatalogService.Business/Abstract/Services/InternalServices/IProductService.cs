using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Business.DTO_s;
using Domain.Entities;

namespace Business.Abstract.Services.InternalServices;

public interface IProductService
{
    Task <IEnumerable<ProductDisplayDto>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(Guid id);
}