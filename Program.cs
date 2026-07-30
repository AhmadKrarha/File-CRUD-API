using CustomerCRUDproject.Data;
using CustomerCRUDproject.SeedData;
using CustomerCRUDproject.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using RabbitMQ.Client;
using System.Text;
using CustomerCRUDproject.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>(); // Register RabbitMqPublisher as a singleton service

builder.Services.AddSingleton<CustomerCRUDproject.Repositories.CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ISimCardService, SimCardService>();
builder.Services.AddScoped<IServicePlanService, ServicePlanService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

Log.Logger = new LoggerConfiguration()            // Configure Serilog
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()                                                     
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)   
    .WriteTo.MSSqlServer(                                                  
        connectionString: connectionString,
        sinkOptions: new Serilog.Sinks.MSSqlServer.MSSqlServerSinkOptions
        {
            TableName = "LogEvents",     
            AutoCreateSqlTable = true    
        })
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddStackExchangeRedisCache(options =>                          // Configure Redis caching
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    options.InstanceName = "CoreApi_"; 
});
builder.Services.AddScoped<MySoapServiceReference.IBookService, MySoapServiceReference.BookServiceClient>(); 
builder.Services.AddScoped<CustomerCRUDproject.Services.WcfBookServiceClient>();
builder.Services.AddScoped<ServicePlanSeeder>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        DbInitializer.Seed(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();   // Maps the beautiful Scalar UI!
}

app.UseHttpsRedirection();
app.MapControllers();


app.Run();


