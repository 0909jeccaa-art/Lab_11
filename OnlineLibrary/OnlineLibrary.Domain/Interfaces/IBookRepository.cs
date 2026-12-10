using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Domain.Interfaces;

/// <summary>
/// Інтерфейс репозиторію для роботи з каталогом електронних книг.
/// </summary>
public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<IEnumerable<Book>> GetByGenreAsync(int genreId);
    Task<IEnumerable<Book>> SearchAsync(string query);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int id);
}
