using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class AppcartitemConfiguration : IEntityTypeConfiguration<cartitem>
    {
        public void Configure(EntityTypeBuilder<cartitem> builder)
        {
            // Primary Key
            builder.HasKey(ci => ci.CartItemId);

            // Saare fields ki configuration
            builder.Property(ci => ci.CartItemId)
                  .HasColumnName("CartItemId")
                  .IsRequired();

            builder.Property(ci => ci.CartId)
                  .HasColumnName("CartId")
                  .IsRequired();

            builder.Property(ci => ci.ProductId)
                  .HasColumnName("ProductId")
                  .IsRequired();

            builder.Property(ci => ci.Quantity)
                  .HasColumnName("Quantity")
                  .IsRequired();

            builder.Property(ci => ci.Price)
                  .HasColumnName("Price")
                  .HasColumnType("decimal(18,2)")
                  .IsRequired();

            builder.Property(ci => ci.AddedAt)
                  .HasColumnName("AddedAt")
                  .HasDefaultValueSql("GETDATE()");
        }
    }
}