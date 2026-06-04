using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Business.Abstract;

public interface IProductService
{
    Task <IEnumerable<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(Guid id);
}