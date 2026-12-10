using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Domain.Interfaces;

/// <summary>
/// Інтерфейс репозиторію для управління підписками читачів.
/// </summary>
public interface ISubscriptionRepository
{
    Task<IEnumerable<Subscription>> GetAllAsync();
    Task<Subscription?> GetByIdAsync(int id);
    Task<Subscription?> GetActiveByUserIdAsync(int userId);
    Task<IEnumerable<Subscription>> GetByUserIdAsync(int userId);
    Task AddAsync(Subscription subscription);
    Task UpdateAsync(Subscription subscription);
}
