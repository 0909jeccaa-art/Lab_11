using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Interfaces;
using OnlineLibrary.Infrastructure.Data;

namespace OnlineLibrary.Infrastructure.Repositories;

/// <summary>
/// Реалізація репозиторію прогресу читання електронних книг.
/// </summary>
public class ReadingProgressRepository : IReadingProgressRepository
{
    private readonly LibraryDbContext _context;

    public ReadingProgressRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<ReadingProgress?> GetByUserAndBookAsync(int userId, int bookId) =>
        await _context.ReadingProgresses
            .FirstOrDefaultAsync(p => p.UserId == userId && p.BookId == bookId);

    public async Task<IEnumerable<ReadingProgress>> GetByUserIdAsync(int userId) =>
        await _context.ReadingProgresses
            .Include(p => p.Book)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.LastReadAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task UpsertAsync(ReadingProgress progress)
    {
        var existing = await _context.ReadingProgresses
            .FirstOrDefaultAsync(p => p.UserId == progress.UserId && p.BookId == progress.BookId);

        if (existing is null)
        {
            await _context.ReadingProgresses.AddAsync(progress);
        }
        else
        {
            existing.CurrentPage = progress.CurrentPage;
            existing.LastReadAt = progress.LastReadAt;
            _context.ReadingProgresses.Update(existing);
        }

        await _context.SaveChangesAsync();
    }
}
