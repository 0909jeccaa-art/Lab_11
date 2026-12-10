using OnlineLibrary.Domain.Enums;

namespace OnlineLibrary.Application.DTOs;

/// <summary>
/// DTO для передачі інформації про підписку користувача.
/// </summary>
public record SubscriptionDto(
    int Id,
    int UserId,
    SubscriptionPlanType PlanType,
    SubscriptionStatus Status,
    DateTime StartDate,
    DateTime EndDate,
    decimal Price,
    bool IsCurrentlyActive);

/// <summary>
/// DTO для оформлення нової підписки.
/// </summary>
public record CreateSubscriptionDto(
    int UserId,
    SubscriptionPlanType PlanType,
    int DurationMonths);
