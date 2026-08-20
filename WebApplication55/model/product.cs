using System.ComponentModel.DataAnnotations;

namespace WebApplication55.model
{
    public class product
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string ImageUrl { get; set; }

        public bool   isActive { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
