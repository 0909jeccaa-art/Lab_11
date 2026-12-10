using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Application.Services;

/// <summary>
/// Сервіс бізнес-логіки для оформлення, перевірки та скасування підписок читачів.
/// </summary>
public class SubscriptionService : ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;

    private static readonly Dictionary<SubscriptionPlanType, decimal> MonthlyPrices = new()
    {
        [SubscriptionPlanType.Free] = 0m,
        [SubscriptionPlanType.Standard] = 199m,
        [SubscriptionPlanType.Premium] = 349m
    };

    public SubscriptionService(ISubscriptionRepository subscriptionRepository)
    {
        _subscriptionRepository = subscriptionRepository;
    }

    public async Task<IEnumerable<SubscriptionDto>> GetUserSubscriptionsAsync(int userId)
    {
        var subscriptions = await _subscriptionRepository.GetByUserIdAsync(userId);
        return subscriptions.Select(MapToDto);
    }

    public async Task<SubscriptionDto?> GetActiveSubscriptionAsync(int userId)
    {
        var active = await _subscriptionRepository.GetActiveByUserIdAsync(userId);
        return active is null ? null : MapToDto(active);
    }

    public async Task<bool> HasActivePaidSubscriptionAsync(int userId)
    {
        var active = await _subscriptionRepository.GetActiveByUserIdAsync(userId);
        return active is not null
            && active.IsCurrentlyActive(DateTime.UtcNow)
            && active.PlanType != SubscriptionPlanType.Free;
    }

    public async Task<SubscriptionDto> SubscribeAsync(CreateSubscriptionDto dto)
    {
        if (dto.UserId <= 0)
            throw new ArgumentException("Некоректний ідентифікатор користувача.", nameof(dto));

        if (dto.DurationMonths is < 1 or > 12)
            throw new ArgumentOutOfRangeException(
                nameof(dto.DurationMonths),
                "Тривалість підписки має становити від 1 до 12 місяців.");

        var existingActive = await _subscriptionRepository.GetActiveByUserIdAsync(dto.UserId);
        if (existingActive is not null && existingActive.IsCurrentlyActive(DateTime.UtcNow))
        {
            existingActive.Status = SubscriptionStatus.Cancelled;
            await _subscriptionRepository.UpdateAsync(existingActive);
        }

        var now = DateTime.UtcNow;
        var monthlyPrice = MonthlyPrices[dto.PlanType];
        // Знижка 15% при оформленні підписки на 12 місяців
        var totalPrice = dto.DurationMonths == 12
            ? Math.Round(monthlyPrice * dto.DurationMonths * 0.85m, 2)
            : monthlyPrice * dto.DurationMonths;

        var subscription = new Subscription
        {
            UserId = dto.UserId,
            PlanType = dto.PlanType,
            Status = SubscriptionStatus.Active,
            StartDate = now,
            EndDate = now.AddMonths(dto.DurationMonths),
            Price = totalPrice
        };

        await _subscriptionRepository.AddAsync(subscription);
        return MapToDto(subscription);
    }

    public async Task<bool> CancelSubscriptionAsync(int subscriptionId)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId);
        if (subscription is null || subscription.Status != SubscriptionStatus.Active)
            return false;

        subscription.Status = SubscriptionStatus.Cancelled;
        await _subscriptionRepository.UpdateAsync(subscription);
        return true;
    }

    private static SubscriptionDto MapToDto(Subscription s) => new(
        s.Id,
        s.UserId,
        s.PlanType,
        s.Status,
        s.StartDate,
        s.EndDate,
        s.Price,
        s.IsCurrentlyActive(DateTime.UtcNow));
}
