using Business.Abstract.Messaging;
using Business.Abstract.Queries;
using Business.Abstract.Repositories;
using Business.Abstract.Services.InternalServices;
using Business.Concrete;
using Infrastructure.Messaging;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using MiniShop.CatalogService.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MiniShopCatalogContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddControllers();
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddScoped<IProductDisplayQueries, ProductRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IStockEventPublisher, MassTransitStockEventPublisher>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMassTransit(conf =>
{
    conf.AddConsumer<OrderCreatedEventConsumer>();

    conf.AddEntityFrameworkOutbox<MiniShopCatalogContext>(options =>
    {
        options.UseSqlServer();
        options.UseBusOutbox();
    });

    conf.UsingRabbitMq((context, cfg) =>
    {

        cfg.Host(
            builder.Configuration.GetConnectionString("RabbitMQ"),
            "/",
            host =>
            {
                host.Username("guest");
                host.Password("guest");
            });

        cfg.ReceiveEndpoint("order-created-queue", endpoint =>
        {
            endpoint.ConfigureConsumer<OrderCreatedEventConsumer>(context);
            endpoint.UseEntityFrameworkOutbox<MiniShopCatalogContext>(
                context);
        });
    });
});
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
            var dbContext = scope.ServiceProvider.GetRequiredService<MiniShopCatalogContext>();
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
