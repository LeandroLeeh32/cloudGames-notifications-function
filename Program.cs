using CloudGames.Notifications.Application.UseCases;
using CloudGames_Notifications_Function.Consumers;
using CloudGames.Notifications.Application.Interfaces;
using CloudGames.Notifications.Infrastructure.Services;
using MassTransit;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<SendWelcomeEmailUseCase>();

builder.Services.AddScoped<SendPurchaseConfirmationEmailUseCase>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<UserCreatedConsumer>();
    x.AddConsumer<PurchaseCreatedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
    });
});

var app = builder.Build();

await app.RunAsync();