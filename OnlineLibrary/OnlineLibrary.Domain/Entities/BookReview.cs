namespace OnlineLibrary.Domain.Entities;

/// <summary>
/// Сутність відгуку та коментаря для обговорення літератури.
/// Підтримує вкладені відповіді через ParentReviewId.
/// </summary>
public class BookReview
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    /// <summary>
    /// Оцінка книги від 1 до 5 (необов'язкова для відповідей у гілці обговорення).
    /// </summary>
    public int? Rating { get; set; }

    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? ParentReviewId { get; set; }
    public BookReview? ParentReview { get; set; }
    public ICollection<BookReview> Replies { get; set; } = new List<BookReview>();
}
