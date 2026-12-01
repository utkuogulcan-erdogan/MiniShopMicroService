using Business.Abstract.Repositories;
using Infrastructure.Messaging;
using Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using MiniShop.OrderService.Business.Abstract.Messaging;
using MiniShop.OrderService.Business.Abstract.Services.InternalServices;
using MiniShop.OrderService.Business.Abstract.Queries;
using MiniShop.OrderService.Business.Abstract.Services.ExternalServices;
using MiniShop.OrderService.Business.Concrete;
using MiniShop.OrderService.Infrastructure.Persistence;
using MiniShop.OrderService.Infrastructure.Persistence.ExternalServices;
using MiniShop.OrderService.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MiniShopOrderContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<IOrderService, OrderManager>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderLineRepository, OrderLineRepository>();
builder.Services.AddScoped<IOrderDisplayQueries, OrderRepository>();
builder.Services.AddScoped<IOrderEventPublisher, MassTransitOrderEventPublisher>();
builder.Services.AddHttpClient<ICatalogServiceClient, CatalogServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ServiceUrls:CatalogService"]);
});

builder.Services.AddMassTransit(conf =>
{

    conf.AddConsumer<OrderStockResultConsumer>();

    conf.AddEntityFrameworkOutbox<MiniShopOrderContext>(options =>
    {
        options.UseSqlServer();
        options.UseBusOutbox();
    });

    conf.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("RabbitMQ"), "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ReceiveEndpoint("order-stock-result-queue", endpoint =>
        {
            endpoint.UseEntityFrameworkOutbox<MiniShopOrderContext>(
                context);

            endpoint.ConfigureConsumer<OrderStockResultConsumer>(
                context);
        });

    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

await ApplyMigrationsAsync(app);

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.MapControllers();

app.Run();

static async Task ApplyMigrationsAsync(WebApplication app)
{
    const int maxAttempts = 10;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            await using var scope = app.Services.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<MiniShopOrderContext>();
            await dbContext.Database.MigrateAsync();
            return;
        }
        catch (Exception exception) when (attempt < maxAttempts)
        {
            app.Logger.LogWarning(
                exception,
                "Database migration attempt {Attempt}/{MaxAttempts} failed. Retrying in 5 seconds...",
                attempt,
                maxAttempts);
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
    }
}
