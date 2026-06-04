using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MiniShop.OrderService.Business.Abstract;

namespace MiniShop.OrderService.WebApi
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("orders")]
        public async Task<IEnumerable<Order>> GetOrders()
        {
            return await _orderService.GetAllOrdersAsync();
        }

        [HttpGet("orders/{id}")]
        public async Task<Order> GetOrderById(Guid id)
        {
            return await _orderService.GetOrderByIdAsync(id);
        }
    }
}