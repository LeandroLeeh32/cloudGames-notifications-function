


using CloudGames.Notifications.Application.UseCases;
using FIAP.Messages;
using MassTransit;

namespace CloudGames_Notifications_Function.Consumers
{
    public class PurchaseCreatedConsumer : IConsumer<PaymentProcessedEvent>
    {
        private readonly SendPurchaseConfirmationEmailUseCase _useCase;

        public PurchaseCreatedConsumer(SendPurchaseConfirmationEmailUseCase useCase)
        {
            _useCase = useCase;
        }

        public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
        {
            await _useCase.ExecuteAsync(context.Message.Email,context.Message.Price,context.Message.Status);
        }
    }
}
