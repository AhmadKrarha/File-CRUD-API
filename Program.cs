using CustomerCRUDproject.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<CustomerCRUDproject.Repositories.CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();   // Maps the beautiful Scalar UI!
}

app.UseHttpsRedirection();
app.MapControllers();


app.Run();


