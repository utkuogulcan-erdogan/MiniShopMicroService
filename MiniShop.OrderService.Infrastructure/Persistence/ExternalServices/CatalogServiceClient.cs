using System.Net.Http.Json;
using MiniShop.OrderService.Business.Abstract.Services.ExternalServices;
using MiniShop.OrderService.Business.DTO_s;
using MiniShop.OrderService.Business.Exceptions;

namespace MiniShop.OrderService.Infrastructure.Persistence.ExternalServices;

public class CatalogServiceClient : ICatalogServiceClient
{
    private HttpClient _httpClient;
    
    public CatalogServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    
    public async Task<CatalogProductDto> GetProductByIdAsync(Guid productId)
    {
        var response = await _httpClient.GetAsync($"api/Catalog/products/{productId}");
        
        if (!response.IsSuccessStatusCode)
        {
            throw new ExternalServiceException($"Failed to retrieve product which product id: {productId}, information from Catalog Service.");
        }
        CatalogProductDto product = response.Content.ReadFromJsonAsync<CatalogProductDto>().Result;
        return product;
    }
}