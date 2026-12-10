using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Interfaces;
using OnlineLibrary.Infrastructure.Data;

namespace OnlineLibrary.Infrastructure.Repositories;

/// <summary>
/// Реалізація репозиторію електронних книг за допомогою Entity Framework Core.
/// </summary>
public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetAllAsync() =>
        await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .AsNoTracking()
            .ToListAsync();

    public async Task<Book?> GetByIdAsync(int id) =>
        await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Book>> GetByGenreAsync(int genreId) =>
        await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Where(b => b.GenreId == genreId)
            .AsNoTracking()
            .ToListAsync();

    public async Task<IEnumerable<Book>> SearchAsync(string query)
    {
        var pattern = query.ToLower();
        return await _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Where(b => b.Title.ToLower().Contains(pattern)
                || b.Description.ToLower().Contains(pattern)
                || (b.Author != null && b.Author.FullName.ToLower().Contains(pattern)))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book is not null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
