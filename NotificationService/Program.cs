using NotificationService;
using NotificationService.Handlers;
using Serilog;

Log.Logger = new LoggerConfiguration()               //Configuring the logging in the consumer 
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/notification-log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting NotificationService (RabbitMQ Consumer)...");

    var builder = Host.CreateDefaultBuilder(args);
    builder.UseSerilog();
    builder.ConfigureServices(services =>
    {
        services.AddSingleton<CrmEventHandler>();
        services.AddHostedService<Worker>();
    });

    var host = builder.Build();
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "NotificationService terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
