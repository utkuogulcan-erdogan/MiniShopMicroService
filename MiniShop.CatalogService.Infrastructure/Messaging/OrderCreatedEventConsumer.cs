using Contracts.IntegrationEvents;
using MassTransit;

namespace Infrastructure.Messaging;

public class OrderCreatedEventConsumer : IConsumer<OrderCreatedIntegrationEvent>
{
    public Task Consume(ConsumeContext<OrderCreatedIntegrationEvent> context)
    {
        var message = context.Message;

        Console.WriteLine($"Order geldi: {message}");

        return Task.CompletedTask;
    }
}