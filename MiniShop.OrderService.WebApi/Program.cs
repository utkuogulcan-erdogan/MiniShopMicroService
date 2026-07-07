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
    conf.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(new Uri(builder.Configuration.GetConnectionString("RabbitMQ")), h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.MapControllers();

app.Run();