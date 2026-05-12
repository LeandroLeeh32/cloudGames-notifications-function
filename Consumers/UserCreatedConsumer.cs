using CloudGames.Notifications.Application.IntegrationEvents.Users;
using CloudGames.Notifications.Application.UseCases;
using MassTransit;

namespace CloudGames_Notifications_Function.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreatedIntegrationEvent>
{
    private readonly SendWelcomeEmailUseCase _useCase;

    public UserCreatedConsumer(SendWelcomeEmailUseCase useCase)
    {
        _useCase = useCase;
    }

    public async Task Consume(ConsumeContext<UserCreatedIntegrationEvent> context)
    {
        await _useCase.ExecuteAsync(context.Message.Name,context.Message.Email);
    }
}