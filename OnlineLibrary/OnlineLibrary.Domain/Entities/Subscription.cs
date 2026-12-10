using OnlineLibrary.Domain.Enums;

namespace OnlineLibrary.Domain.Entities;

/// <summary>
/// Сутність підписки користувача на сервіс онлайн-бібліотеки.
/// </summary>
public class Subscription
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public SubscriptionPlanType PlanType { get; set; }
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Price { get; set; }

    /// <summary>
    /// Перевіряє, чи є підписка активною на вказаний момент часу.
    /// </summary>
    public bool IsCurrentlyActive(DateTime utcNow) =>
        Status == SubscriptionStatus.Active && StartDate <= utcNow && EndDate >= utcNow;
}
