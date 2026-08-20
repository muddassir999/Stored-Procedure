namespace WebApplication55.model
{
    public class order
    {
        public int OrderId { get; set; }

        public string OrderNumber { get; set; }

        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }

        public string OrderStatus { get; set; }

        public string PaymentMethod { get; set; }

        public string PaymentStatus { get; set; }

        public string ShippingAddress { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
