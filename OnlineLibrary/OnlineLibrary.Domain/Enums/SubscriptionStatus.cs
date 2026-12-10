namespace OnlineLibrary.Domain.Enums;

/// <summary>
/// Поточний стан підписки користувача.
/// </summary>
public enum SubscriptionStatus
{
    /// <summary>Підписка активна.</summary>
    Active = 1,

    /// <summary>Термін дії підписки закінчився.</summary>
    Expired = 2,

    /// <summary>Підписку скасовано користувачем.</summary>
    Cancelled = 3
}
