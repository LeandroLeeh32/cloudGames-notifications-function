
using CloudGames.Notifications.Application.IntegrationEvents.Purchases;
using MassTransit;

namespace CloudGames_Notifications_Function.Consumers
{
    public class PurchaseCreatedConsumer : IConsumer<PurchaseCreatedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<PurchaseCreatedIntegrationEvent> context)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("EVENTO RECEBIDO VIA RABBITMQ");
            Console.WriteLine($"Usuário: {context.Message.Email}");
            Console.WriteLine($"Status: {context.Message.Status}");
            Console.WriteLine($"Price: {context.Message.Price}");
            Console.WriteLine($"GameId: {context.Message.GameId}");
            Console.WriteLine("====================================");

            await Task.CompletedTask;
        }
    }
}
