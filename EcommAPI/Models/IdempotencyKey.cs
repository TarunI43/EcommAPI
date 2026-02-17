using System.Text.Json.Serialization;

namespace EcommAPI.Models
{
    public class IdempotencyKey
    {
        public Guid Id { get; set; }

        public string IdempotencyKeyValue { get; set; } = string.Empty;

        public string RequestHash { get; set; } = string.Empty;

        public string ResponseData { get; set; } = string.Empty;

        public int StatusCode { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiryAt { get; set; }
    }
}
