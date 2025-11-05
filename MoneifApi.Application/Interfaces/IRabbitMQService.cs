namespace MoneifApi.Application.Interfaces;

public interface IRabbitMQService
{
    Task PublishTransactionNotificationAsync(string userId, string message);
}