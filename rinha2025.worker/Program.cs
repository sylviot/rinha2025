using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using rinha2025.shared.Services;
using rinha2025.worker.Services;

namespace rinha2025.worker
{
    public class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateApplicationBuilder(args);

            builder.Logging.SetMinimumLevel(LogLevel.Critical);

            builder.Services.AddHttpClient();
            builder.Services.AddScoped<DatabaseService, DatabaseService>();
            builder.Services.AddSingleton<ChannelService, ChannelService>();

            builder.Services.AddHostedService<PaymentBackgroundService>();

            var app = builder.Build();
            app.Run();
        }
    }
}
