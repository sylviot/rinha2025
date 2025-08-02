using System.Text.Json.Serialization;

namespace rinha2025.shared.Dtos
{
    public class PaymentPayload
    {
        public Guid CorrelationId { get; set; }
        public decimal Amount { get; set; }
        public DateTime RequestedAt { get; set; }
    }
}
