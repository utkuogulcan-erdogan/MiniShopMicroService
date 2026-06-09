using MiniShop.OrderService.Business.DTO_s;

namespace MiniShop.OrderService.Business.Abstract.Services.ExternalServices;

public interface ICatalogServiceClient
{
    Task <CatalogProductDto> GetProductByIdAsync(Guid productId);
    Task DecreaseStockAsync (Guid productId, int quantity);
}