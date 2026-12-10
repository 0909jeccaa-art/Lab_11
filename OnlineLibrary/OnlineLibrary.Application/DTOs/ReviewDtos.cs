namespace OnlineLibrary.Application.DTOs;

/// <summary>
/// DTO для відображення відгуку або коментаря в обговоренні книги.
/// </summary>
public record ReviewDto(
    int Id,
    int BookId,
    int UserId,
    string? UserName,
    int? Rating,
    string Comment,
    DateTime CreatedAt,
    int? ParentReviewId);

/// <summary>
/// DTO для створення відгуку або відповіді в гілці обговорення.
/// </summary>
public record CreateReviewDto(
    int BookId,
    int UserId,
    int? Rating,
    string Comment,
    int? ParentReviewId = null);
