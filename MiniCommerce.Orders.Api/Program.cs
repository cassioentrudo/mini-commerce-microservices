using Microsoft.EntityFrameworkCore;
using MiniCommerce.Orders.Api.Data;
using MiniCommerce.Orders.Api.Messaging.Events;
using MiniCommerce.Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("OrdersDb")));

builder.Services.AddHttpClient<CatalogService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5235/");
});

builder.Services.AddHttpClient<CustomerService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5156/");
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<RabbitMqPublisher>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();