using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using rinha2025.shared.Dtos;
using rinha2025.shared.Services;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Channels;

namespace rinha2025.worker.Services
{
    public class PaymentBackgroundService : BackgroundService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentBackgroundService> _logger;
        private readonly DatabaseService _databaseService;
        private readonly string _gatewayUrl;
        private readonly string _channelName;

        public PaymentBackgroundService(IConfiguration configuration, IHttpClientFactory httpClientFactory, ILogger<PaymentBackgroundService> logger, DatabaseService databaseService)
        {
            _httpClient = httpClientFactory.CreateClient();
            _logger=logger;
            _databaseService = databaseService;
            _gatewayUrl = configuration["ExternalServices:Gateway:Url"]!;
            _channelName = configuration["ChannelName"]!;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation($"[{nameof(PaymentBackgroundService)}] ExecuteAsync");

            var channel = Channel.CreateUnbounded<PostgresNotification>(new UnboundedChannelOptions()
            {
                SingleWriter = false,
                SingleReader = false,
            });

            using var connection = await _databaseService.Connection();


            await Task.WhenAny(SetupPostgresAsync(stoppingToken), ProcessChannelAsync(stoppingToken))
                .ConfigureAwait(false);

            async Task SetupPostgresAsync(CancellationToken stoppingToken)
            {
                _logger.LogInformation("[SubscribeWorker] SetupPostgresAsync");
                using var connection = await _databaseService.Connection();

                connection.Notification += (sender, x) =>
                {
                    var notification = new PostgresNotification
                    {
                        Event = x.Payload,
                    };

                    channel.Writer.TryWrite(notification);
                };

                using (var command = new NpgsqlCommand($"LISTEN {_channelName}", connection))
                {
                    await command.ExecuteNonQueryAsync(stoppingToken)
                        .ConfigureAwait(false);

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        await connection.WaitAsync(stoppingToken).ConfigureAwait(false);
                    }
                }
            }

            async Task ProcessChannelAsync(CancellationToken stoppingToken)
            {
                _logger.LogInformation("[SubscribeWorker] ProcessChannelAsync");

                while (!stoppingToken.IsCancellationRequested)
                {
                    await foreach (var message in channel.Reader.ReadAllAsync(stoppingToken).ConfigureAwait(false))
                    {
                        var payload = JsonSerializer.Deserialize<PaymentPayload>(message.Event)!;

                        try
                        {
                            var response = await _httpClient.PostAsJsonAsync($"{_gatewayUrl}/payments", payload, stoppingToken);
                            var content = await response.Content.ReadAsStringAsync();

                            if (response.IsSuccessStatusCode)
                            {
                                await _databaseService.UpdateStatus(payload.CorrelationId);
                                continue;
                            }

                            await _databaseService.UpdateChannel(payload.CorrelationId);
                        }
                        catch
                        {
                            await _databaseService.UpdateChannel(payload.CorrelationId);
                        }
                    }
                }
            }
        }
    }
}