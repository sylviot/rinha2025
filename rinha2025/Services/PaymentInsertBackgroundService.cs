using rinha2025.shared.Services;
using System.Text.Json;

namespace rinha2025.Services
{
    public class PaymentInsertBackgroundService : BackgroundService
    {
        private readonly ILogger<PaymentInsertBackgroundService> _logger;

        private readonly ChannelService _channelService;
        private readonly DatabaseService _databaseService;

        public PaymentInsertBackgroundService(ILogger<PaymentInsertBackgroundService> logger, ChannelService channelService, DatabaseService databaseService)
        {
            logger.LogInformation("[SubscribeWorker]");

            _logger = logger;
            _channelService = channelService;
            _databaseService = databaseService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation($"[{nameof(PaymentInsertBackgroundService)}] ExecuteAsync");

            await Task.WhenAny(ProcessChannelAsync(stoppingToken)).ConfigureAwait(false);

            async Task ProcessChannelAsync(CancellationToken stoppingToken)
            {
                _logger.LogInformation($"[{nameof(PaymentInsertBackgroundService)}] ProcessChannelAsync");

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        await foreach (var message in _channelService.channel.Reader.ReadAllAsync(stoppingToken).ConfigureAwait(false))
                        {
                            await _databaseService.Add(message.CorrelationId, message.Amount, message.RequestedAt);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogInformation($"Error: {ex.Message}");
                    }
                }
            }
        }
    }
}
