using Microsoft.AspNetCore.Mvc;
using rinha2025.shared.Dtos;
using rinha2025.shared.Services;

namespace rinha2025.Controllers
{
    public class PaymentBody
    {
        public Guid CorrelationId { get; set; }
        public decimal Amount { get; set; }
    }


    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly DatabaseService _databaseService;
        private readonly ChannelService _channelService;

        public PaymentsController(DatabaseService databaseService, ChannelService channelService)
        {
            _databaseService = databaseService;
            _channelService = channelService;
        }

        [HttpPost("/payments")]
        public async Task<IActionResult> Payments([FromBody] PaymentBody body, CancellationToken cancellationToken = default)
        {
            var payload = new PaymentPayload()
            {
                CorrelationId = body.CorrelationId,
                Amount = body.Amount,
                RequestedAt = DateTime.UtcNow
            };

            await _channelService.channel.Writer.WriteAsync(payload, cancellationToken);

            return Ok();
        }

        [HttpGet("/payments-summary")]
        public async Task<IActionResult> PaymentsSummary([FromQuery] DateTime? @from, [FromQuery] DateTime? @to)
        {
            var paymentSummary = await _databaseService.Summary(@from, @to);

            return Ok(paymentSummary);
        }
    }
}
