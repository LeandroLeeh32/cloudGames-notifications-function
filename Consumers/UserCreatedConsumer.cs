using CloudGames.Notifications.Application.IntegrationEvents.Users;
using MassTransit;

namespace CloudGames.Notifications.Function.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<UserCreatedIntegrationEvent> context)
    {
        Console.WriteLine("====================================");
        Console.WriteLine("EVENTO RECEBIDO VIA RABBITMQ");
        Console.WriteLine($"Usuário: {context.Message.Name}");
        Console.WriteLine($"Email: {context.Message.Email}");
        Console.WriteLine("====================================");

        await Task.CompletedTask;
    }
}