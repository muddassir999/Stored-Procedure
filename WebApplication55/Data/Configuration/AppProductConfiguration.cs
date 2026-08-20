using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using WebApplication55.model;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace WebApplication55.Data.Configuration
{
    
    public class AppProductConfiguration :IEntityTypeConfiguration<product>
    {
    public void Configure(EntityTypeBuilder<product> entity)
        {
            entity.ToTable("dbo.Products");
            entity.HasKey(e => e.ProductId);
            entity.Property(e => e.ProductName).HasColumnName("ProductName");
            entity.Property(e => e.Price).HasColumnName("Price");
            entity.Property(e => e.Stock).HasColumnName("Stock");
            entity.Property(e => e.ImageUrl).HasColumnName("ImageUrl");
            entity.Property(e => e.isActive).HasColumnName("isActive");
            entity.Property(e => e.Description).HasColumnName("Description");


        }
    }
    
}
