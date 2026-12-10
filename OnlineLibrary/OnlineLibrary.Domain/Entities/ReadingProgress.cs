namespace OnlineLibrary.Domain.Entities;

/// <summary>
/// Сутність прогресу читання електронної книги користувачем.
/// </summary>
public class ReadingProgress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public int CurrentPage { get; set; }
    public DateTime LastReadAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Обчислює відсоток прочитаного тексту книги.
    /// </summary>
    public double GetCompletionPercentage(int totalPages)
    {
        if (totalPages <= 0) return 0;
        return Math.Min(100.0, Math.Round((double)CurrentPage / totalPages * 100.0, 2));
    }
}
