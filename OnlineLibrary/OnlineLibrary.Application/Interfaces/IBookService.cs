using OnlineLibrary.Application.DTOs;

namespace OnlineLibrary.Application.Interfaces;

/// <summary>
/// Інтерфейс сервісу бізнес-логіки для роботи з електронними книгами та читанням.
/// </summary>
public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<IEnumerable<BookDto>> SearchBooksAsync(string query);
    Task<BookDto> AddBookAsync(CreateBookDto dto);
    Task<bool> UpdateBookAsync(int id, CreateBookDto dto);
    Task<bool> DeleteBookAsync(int id);

    /// <summary>
    /// Перевіряє права підписки користувача та надає доступ до читання книги разом із прогресом.
    /// </summary>
    Task<BookReadAccessResultDto> RequestBookReadingAsync(int userId, int bookId);

    /// <summary>
    /// Оновлює поточну сторінку читання користувача та повертає відсоток завершення.
    /// </summary>
    Task<double> UpdateReadingProgressAsync(UpdateReadingProgressDto dto);
}
