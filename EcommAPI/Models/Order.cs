namespace EcommAPI.Models
{
    public class Order
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string OrderNumber { get; set; } = default!;
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get;  set; }
        public string Currency { get; set; } = "INR";
        public string ShippingAddress { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public byte[] RowVersion { get; set; } = default!;

        public List<OrderItem> Items { get; set; } = new();
    }
}
