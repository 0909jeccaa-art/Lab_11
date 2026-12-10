namespace OnlineLibrary.Domain.Entities;

/// <summary>
/// Сутність електронної книги в каталозі онлайн-бібліотеки.
/// </summary>
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public int PageCount { get; set; }
    public string ContentUrl { get; set; } = string.Empty;

    /// <summary>
    /// Вказує, чи потрібна активна платна підписка (Standard або Premium) для читання книги.
    /// </summary>
    public bool RequiresSubscription { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public ICollection<BookReview> Reviews { get; set; } = new List<BookReview>();
    public ICollection<ReadingProgress> ReadingProgresses { get; set; } = new List<ReadingProgress>();
}
