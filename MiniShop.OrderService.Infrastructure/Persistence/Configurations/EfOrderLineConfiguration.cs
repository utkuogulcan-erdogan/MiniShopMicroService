using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MiniShop.OrderService.Infrastructure.Persistence.Configurations;

public class EfOrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.HasKey(ol => ol.Id);
        builder.Property(ol => ol.Id).ValueGeneratedOnAdd();
        builder.Property(ol => ol.ProductName).IsRequired();
        builder.Property(ol=>ol.ProductId).IsRequired();
        builder.Property(ol => ol.Quantity).IsRequired();
        builder.Property(ol => ol.UnitPrice).IsRequired();
        builder.HasOne(ol=>ol.Order)
            .WithMany(o=>o.OrderLines)
            .HasForeignKey(ol=>ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}