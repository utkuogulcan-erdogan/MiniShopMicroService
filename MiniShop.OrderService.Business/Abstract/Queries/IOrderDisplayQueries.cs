using MiniShop.OrderService.Business.DTO_s;

namespace MiniShop.OrderService.Business.Abstract.Queries;

public interface IOrderDisplayQueries 
{
    Task <IEnumerable<OrderDisplayDto>> GetAllOrdersAsync();
}