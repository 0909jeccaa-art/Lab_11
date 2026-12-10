using OnlineLibrary.Application.DTOs;

namespace OnlineLibrary.Application.Interfaces;

/// <summary>
/// Інтерфейс сервісу бізнес-логіки для управління підписками користувачів.
/// </summary>
public interface ISubscriptionService
{
    Task<IEnumerable<SubscriptionDto>> GetUserSubscriptionsAsync(int userId);
    Task<SubscriptionDto?> GetActiveSubscriptionAsync(int userId);
    Task<bool> HasActivePaidSubscriptionAsync(int userId);
    Task<SubscriptionDto> SubscribeAsync(CreateSubscriptionDto dto);
    Task<bool> CancelSubscriptionAsync(int subscriptionId);
}
