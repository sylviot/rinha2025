namespace rinha2025.shared.Dtos
{
    public record PaymentSumaryData(int totalRequests, decimal totalAmount);
    public class PaymentSumary
    {
        public required PaymentSumaryData Default { get; set; }
        public required PaymentSumaryData Fallback { get; set; }
    }
}
