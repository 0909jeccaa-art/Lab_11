using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Domain.Interfaces;

/// <summary>
/// Інтерфейс репозиторію для збереження та отримання прогресу читання книг.
/// </summary>
public interface IReadingProgressRepository
{
    Task<ReadingProgress?> GetByUserAndBookAsync(int userId, int bookId);
    Task<IEnumerable<ReadingProgress>> GetByUserIdAsync(int userId);
    Task UpsertAsync(ReadingProgress progress);
}
