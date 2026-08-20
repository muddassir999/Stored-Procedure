using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class AppOrderItemConfiguration : IEntityTypeConfiguration<orderItem>
    {
        public void Configure(EntityTypeBuilder<orderItem> builder)
        {
            builder.ToTable("OrderItems");

            // Primary Key
            builder.HasKey(x => x.OrderItemId);

            builder.Property(x => x.OrderItemId)
                .ValueGeneratedOnAdd();

            // Order Id
            builder.Property(x => x.OrderId)
                .IsRequired();

            // Product Id
            builder.Property(x => x.ProductId)
                .IsRequired();

            // Quantity
            builder.Property(x => x.Quantity)
                .IsRequired();

            // Price
            builder.Property(x => x.Price)
                .IsRequired();
        }
    }
}