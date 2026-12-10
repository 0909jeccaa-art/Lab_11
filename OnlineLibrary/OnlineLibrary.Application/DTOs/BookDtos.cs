namespace OnlineLibrary.Application.DTOs;

/// <summary>
/// DTO для відображення інформації про книгу.
/// </summary>
public record BookDto(
    int Id,
    string Title,
    string Isbn,
    string Description,
    int PublicationYear,
    int PageCount,
    bool RequiresSubscription,
    int AuthorId,
    string? AuthorName,
    int GenreId,
    string? GenreName);

/// <summary>
/// DTO для додавання або оновлення книги в каталозі.
/// </summary>
public record CreateBookDto(
    string Title,
    string Isbn,
    string Description,
    int PublicationYear,
    int PageCount,
    string ContentUrl,
    bool RequiresSubscription,
    int AuthorId,
    int GenreId);

/// <summary>
/// Результат перевірки прав доступу користувача до читання електронної книги.
/// </summary>
public record BookReadAccessResultDto(
    bool HasAccess,
    string Message,
    string? ContentUrl,
    int LastReadPage,
    double CompletionPercentage);

/// <summary>
/// Запит на оновлення прогресу читання книги.
/// </summary>
public record UpdateReadingProgressDto(
    int UserId,
    int BookId,
    int CurrentPage);
