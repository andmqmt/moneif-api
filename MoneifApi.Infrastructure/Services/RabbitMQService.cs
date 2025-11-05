using MoneifApi.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace MoneifApi.Infrastructure.Services;

public class RabbitMQService : IRabbitMQService
{
    private readonly ILogger<RabbitMQService> _logger;

    public RabbitMQService(ILogger<RabbitMQService> logger)
    {
        _logger = logger;
        _logger.LogInformation("RabbitMQService inicializado em modo mock para desenvolvimento");
    }

    public async Task PublishTransactionNotificationAsync(string userId, string message)
    {
        // Mock implementation for development
        _logger.LogInformation("Notificação mock para {UserId}: {Message}", userId, message);
        await Task.CompletedTask;
    }
}