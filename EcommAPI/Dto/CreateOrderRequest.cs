namespace EcommAPI.Dto
{
    public class CreateOrderRequest
    {
        public Guid UserId { get; set; }
        public string ShippingAddress { get; set; } = default!;
        public List<CreateOrderItemRequest> Items { get; set; } = new();
    }
}
