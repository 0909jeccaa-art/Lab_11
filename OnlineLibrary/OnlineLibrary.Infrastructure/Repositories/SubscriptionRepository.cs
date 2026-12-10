using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;
using OnlineLibrary.Domain.Interfaces;
using OnlineLibrary.Infrastructure.Data;

namespace OnlineLibrary.Infrastructure.Repositories;

/// <summary>
/// Реалізація репозиторію підписок читачів на основі Entity Framework Core.
/// </summary>
public class SubscriptionRepository : ISubscriptionRepository
{
    private readonly LibraryDbContext _context;

    public SubscriptionRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Subscription>> GetAllAsync() =>
        await _context.Subscriptions
            .AsNoTracking()
            .ToListAsync();

    public async Task<Subscription?> GetByIdAsync(int id) =>
        await _context.Subscriptions.FindAsync(id);

    public async Task<Subscription?> GetActiveByUserIdAsync(int userId)
    {
        var now = DateTime.UtcNow;
        return await _context.Subscriptions
            .Where(s => s.UserId == userId
                && s.Status == SubscriptionStatus.Active
                && s.StartDate <= now
                && s.EndDate >= now)
            .OrderByDescending(s => s.EndDate)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Subscription>> GetByUserIdAsync(int userId) =>
        await _context.Subscriptions
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.StartDate)
            .AsNoTracking()
            .ToListAsync();

    public async Task AddAsync(Subscription subscription)
    {
        await _context.Subscriptions.AddAsync(subscription);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Subscription subscription)
    {
        _context.Subscriptions.Update(subscription);
        await _context.SaveChangesAsync();
    }
}
