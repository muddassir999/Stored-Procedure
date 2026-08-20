using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class AppOrderConfiguration : IEntityTypeConfiguration<order>
    {
        public void Configure(EntityTypeBuilder<order> builder)
        {
            builder.ToTable("Orders");

            // Primary Key
            builder.HasKey(x => x.OrderId);

            builder.Property(x => x.OrderId)
                .ValueGeneratedOnAdd();

            // Order Number
            builder.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            // User Id
            builder.Property(x => x.UserId)
                .IsRequired();

            // Total Amount
            builder.Property(x => x.TotalAmount)
                .IsRequired()
                .HasPrecision(18, 2);

            // Order Status
            builder.Property(x => x.OrderStatus)
                .IsRequired()
                .HasMaxLength(50);

            // Payment Method
            builder.Property(x => x.PaymentMethod)
                .IsRequired()
                .HasMaxLength(50);

            // Payment Status
            builder.Property(x => x.PaymentStatus)
                .IsRequired()
                .HasMaxLength(50);

            // Shipping Address
            builder.Property(x => x.ShippingAddress)
                .IsRequired()
                .HasMaxLength(500);

            // Created At
            builder.Property(x => x.CreatedAt)
                .IsRequired();
        }
    }
}