using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class AppcartConfiguration : IEntityTypeConfiguration<cart>
    {
        public void Configure(EntityTypeBuilder<cart> builder)
        {
            builder.HasKey(c => c.CartId);
            builder.Property(c => c.UserId).IsRequired();
            builder.Property(c => c.CreatedAt).HasDefaultValueSql("GETDATE()");
        }
    }
}