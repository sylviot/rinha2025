using rinha2025.Services;
using rinha2025.shared.Services;

namespace rinha2025
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateSlimBuilder(args);

            builder.Logging.SetMinimumLevel(LogLevel.Critical);

            builder.Services.AddScoped<DatabaseService, DatabaseService>();
            builder.Services.AddSingleton<ChannelService, ChannelService>();
            builder.Services.AddControllers();

            builder.Services.AddHostedService<PaymentInsertBackgroundService>();

            var app = builder.Build();
            app.MapDefaultControllerRoute();
            app.MapControllers();
            app.Run();
        }
    }
}
