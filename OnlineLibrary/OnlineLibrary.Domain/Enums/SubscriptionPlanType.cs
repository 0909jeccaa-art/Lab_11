namespace OnlineLibrary.Domain.Enums;

/// <summary>
/// Тарифний план підписки користувача онлайн-бібліотеки.
/// </summary>
public enum SubscriptionPlanType
{
    /// <summary>Безкоштовний доступ до відкритого каталогу книг.</summary>
    Free = 0,

    /// <summary>Стандартна підписка з доступом до основного фонду електронних книг.</summary>
    Standard = 1,

    /// <summary>Преміум-підписка з доступом до новинок та ексклюзивних видань.</summary>
    Premium = 2
}
