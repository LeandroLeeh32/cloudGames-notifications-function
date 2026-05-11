namespace CloudGames.Notifications.Application.IntegrationEvents.Users;



public class UserCreatedIntegrationEvent
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}