using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Interfaces;
using OnlineLibrary.Infrastructure.Data;

namespace OnlineLibrary.Infrastructure.Repositories;

/// <summary>
/// Реалізація репозиторію відгуків та обговорень літератури.
/// </summary>
public class ReviewRepository : IReviewRepository
{
    private readonly LibraryDbContext _context;

    public ReviewRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BookReview>> GetByBookIdAsync(int bookId) =>
        await _context.BookReviews
            .Include(r => r.User)
            .Where(r => r.BookId == bookId)
            .OrderByDescending(r => r.CreatedAt)
            .AsNoTracking()
            .ToListAsync();

    public async Task<BookReview?> GetByIdAsync(int id) =>
        await _context.BookReviews
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(BookReview review)
    {
        await _context.BookReviews.AddAsync(review);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(BookReview review)
    {
        _context.BookReviews.Update(review);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var review = await _context.BookReviews.FindAsync(id);
        if (review is not null)
        {
            _context.BookReviews.Remove(review);
            await _context.SaveChangesAsync();
        }
    }
}
