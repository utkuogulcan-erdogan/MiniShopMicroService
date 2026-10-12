using Domain.Entities;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace MiniShop.OrderService.Infrastructure.Persistence;

public class MiniShopOrderContext : DbContext
{
    public MiniShopOrderContext(DbContextOptions<MiniShopOrderContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MiniShopOrderContext).Assembly);

        base.OnModelCreating(modelBuilder);
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
    
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderLine> OrderLines { get; set; }
    
}