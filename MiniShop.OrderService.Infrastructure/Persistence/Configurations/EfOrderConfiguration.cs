using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniShop.OrderService.Infrastructure.Persistence.Configurations;

public class EfOrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedOnAdd();
        builder.Property(o => o.TotalPrice).IsRequired();
        builder.HasMany(o=>o.OrderLines)
            .WithOne(ol=>ol.Order)
            .HasForeignKey(ol=>ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}