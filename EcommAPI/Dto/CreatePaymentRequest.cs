namespace EcommAPI.Dto
{
    public class CreatePaymentRequest
    {
        public Guid OrderId { get; set; }
        public string PaymentMethod { get; set; } // Card, UPI, etc.
    }
}
