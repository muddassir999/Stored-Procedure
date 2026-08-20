using System.ComponentModel.DataAnnotations;

namespace WebApplication55.model
{
    public class cart
    {
        [Key]
        public int CartId { get; set; }

        public int UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
