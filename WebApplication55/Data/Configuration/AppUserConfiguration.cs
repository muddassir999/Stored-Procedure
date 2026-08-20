using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using WebApplication55.model;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace WebApplication55.Data.Configuration
{

    public class AppUserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> entity)
        {
            entity.ToTable("dbo.Users");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserGuid).HasColumnName("UserGuid");
            entity.Property(e => e.FullName).HasColumnName("FullName");
            entity.Property(e => e.Email).HasColumnName("Email");
            entity.Property(e => e.Phone).HasColumnName("Phone");
            entity.Property(e => e.PasswordHash).HasColumnName("PasswordHash");
            entity.Property(e => e.PasswordSalt).HasColumnName("PasswordSalt");
            entity.Property(e => e.IsActive).HasColumnName("IsActive");
            entity.Property(e => e.IsEmailVerified).HasColumnName("IsEmailVerified");
            entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
            entity.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");

        }
    }

}
