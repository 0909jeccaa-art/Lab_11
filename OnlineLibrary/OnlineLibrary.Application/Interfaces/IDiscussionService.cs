using OnlineLibrary.Application.DTOs;

namespace OnlineLibrary.Application.Interfaces;

/// <summary>
/// Інтерфейс сервісу бізнес-логіки для відгуків та обговорень літератури.
/// </summary>
public interface IDiscussionService
{
    Task<IEnumerable<ReviewDto>> GetBookDiscussionAsync(int bookId);
    Task<double> GetAverageRatingAsync(int bookId);
    Task<ReviewDto> AddReviewOrReplyAsync(CreateReviewDto dto);
    Task<bool> DeleteReviewAsync(int reviewId);
}
