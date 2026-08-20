using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication55.model
{
    public class UserSession
    {
        [Key]
        public int SessionId { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public string  AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public string IpAddress { get; set; }

        public string DeviceInfo { get; set; }

        public bool IsActive { get; set; }

        public DateTime LoginTime { get; set; }

        public DateTime LogoutTime { get; set; }

    }
}
