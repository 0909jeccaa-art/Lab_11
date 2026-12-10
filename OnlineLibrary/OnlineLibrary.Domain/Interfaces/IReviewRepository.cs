using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Domain.Interfaces;

/// <summary>
/// Інтерфейс репозиторію для роботи з відгуками та обговореннями книг.
/// </summary>
public interface IReviewRepository
{
    Task<IEnumerable<BookReview>> GetByBookIdAsync(int bookId);
    Task<BookReview?> GetByIdAsync(int id);
    Task AddAsync(BookReview review);
    Task UpdateAsync(BookReview review);
    Task DeleteAsync(int id);
}
