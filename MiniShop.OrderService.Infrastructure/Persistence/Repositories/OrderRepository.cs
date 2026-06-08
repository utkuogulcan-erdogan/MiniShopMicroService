using Business.Abstract.Repositories;
using Domain.Entities;
using Infrastructure.Persistence.EntityFramework;
using Microsoft.EntityFrameworkCore;
using MiniShop.OrderService.Business.Abstract.Queries;
using MiniShop.OrderService.Business.DTO_s;
using MiniShop.OrderService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class OrderRepository : EfEntityRepositoryBase<Order,MiniShopOrderContext>,IOrderRepository , IOrderDisplayQueries
{
    public OrderRepository(MiniShopOrderContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<OrderDisplayDto>> GetAllOrdersAsync()
    {
        return await _context.Orders.Select(o => new OrderDisplayDto
        {
            Id = o.Id,
            TotalAmount = o.TotalPrice,
            OrderItems = o.OrderLines.Select(oi => new OrderItemDisplayDto
            {
                Id = oi.Id,
                ProductName = oi.ProductName,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            }).ToList()
        }).ToListAsync();
    }
}