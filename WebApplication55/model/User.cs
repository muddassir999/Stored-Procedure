using System.ComponentModel.DataAnnotations;

namespace WebApplication55.model
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public Guid UserGuid { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public long? Phone { get; set; }
        //public string Password { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public int IsActive { get; set; }
        public int IsEmailVerified { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}