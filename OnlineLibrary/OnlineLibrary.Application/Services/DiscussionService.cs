using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Application.Services;

/// <summary>
/// Сервіс бізнес-логіки для відгуків, оцінок та обговорення книг читачами.
/// </summary>
public class DiscussionService : IDiscussionService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookRepository _bookRepository;

    public DiscussionService(IReviewRepository reviewRepository, IBookRepository bookRepository)
    {
        _reviewRepository = reviewRepository;
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<ReviewDto>> GetBookDiscussionAsync(int bookId)
    {
        var reviews = await _reviewRepository.GetByBookIdAsync(bookId);
        return reviews.Select(MapToDto);
    }

    public async Task<double> GetAverageRatingAsync(int bookId)
    {
        var reviews = await _reviewRepository.GetByBookIdAsync(bookId);
        var ratedReviews = reviews.Where(r => r.Rating.HasValue).ToList();

        if (ratedReviews.Count == 0)
            return 0.0;

        return Math.Round(ratedReviews.Average(r => r.Rating!.Value), 2);
    }

    public async Task<ReviewDto> AddReviewOrReplyAsync(CreateReviewDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Comment))
            throw new ArgumentException("Текст коментаря не може бути порожнім.", nameof(dto));

        if (dto.Comment.Trim().Length > 2000)
            throw new ArgumentException("Довжина коментаря не повинна перевищувати 2000 символів.", nameof(dto));

        var book = await _bookRepository.GetByIdAsync(dto.BookId);
        if (book is null)
            throw new KeyNotFoundException($"Книгу з Id={dto.BookId} не знайдено.");

        if (dto.ParentReviewId is null)
        {
            if (dto.Rating is null or < 1 or > 5)
                throw new ArgumentOutOfRangeException(
                    nameof(dto.Rating),
                    "Для основного відгуку про книгу необхідно вказати оцінку від 1 до 5.");
        }
        else
        {
            var parent = await _reviewRepository.GetByIdAsync(dto.ParentReviewId.Value);
            if (parent is null || parent.BookId != dto.BookId)
                throw new InvalidOperationException("Батьківський коментар не знайдено для цієї книги.");

            if (dto.Rating.HasValue && dto.Rating is < 1 or > 5)
                throw new ArgumentOutOfRangeException(
                    nameof(dto.Rating),
                    "Оцінка книги має бути в діапазоні від 1 до 5.");
        }

        var review = new BookReview
        {
            BookId = dto.BookId,
            UserId = dto.UserId,
            Rating = dto.Rating,
            Comment = dto.Comment.Trim(),
            ParentReviewId = dto.ParentReviewId,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);
        return MapToDto(review);
    }

    public async Task<bool> DeleteReviewAsync(int reviewId)
    {
        var existing = await _reviewRepository.GetByIdAsync(reviewId);
        if (existing is null) return false;

        await _reviewRepository.DeleteAsync(reviewId);
        return true;
    }

    private static ReviewDto MapToDto(BookReview r) => new(
        r.Id,
        r.BookId,
        r.UserId,
        r.User?.FullName,
        r.Rating,
        r.Comment,
        r.CreatedAt,
        r.ParentReviewId);
}
