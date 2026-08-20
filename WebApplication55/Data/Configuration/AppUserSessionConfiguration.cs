
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class AppUserSessionConfiguration: IEntityTypeConfiguration<UserSession>
    {
    public void Configure(EntityTypeBuilder<UserSession> entity)
        {
            entity.ToTable("dbo.UserSession");
            entity.HasKey(e => e.SessionId);
            entity.Property(e => e.UserId).HasColumnName("UserId");
            entity.Property(e => e.AccessToken).HasColumnName("AccessToken");
            entity.Property(e => e.RefreshToken).HasColumnName("RefreshToken");
            entity.Property(e => e.IpAddress).HasColumnName("IpAddress");
            entity.Property(e => e.DeviceInfo).HasColumnName("DeviceInfo");
            entity.Property(e => e.IsActive).HasColumnName("IsActive");
            entity.Property(e => e.LoginTime).HasColumnName("LoginTime");
            entity.Property(e => e.LogoutTime).HasColumnName("LogoutTime");
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e=>e.UserId);
        }
    }
}
