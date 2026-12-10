using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Interfaces;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Application.Services;

/// <summary>
/// Сервіс бізнес-логіки для роботи з каталогом електронних книг,
/// перевірки прав доступу за підпискою та відстеження прогресу читання.
/// </summary>
public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IReadingProgressRepository _progressRepository;

    public BookService(
        IBookRepository bookRepository,
        ISubscriptionRepository subscriptionRepository,
        IReadingProgressRepository progressRepository)
    {
        _bookRepository = bookRepository;
        _subscriptionRepository = subscriptionRepository;
        _progressRepository = progressRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        var books = await _bookRepository.GetAllAsync();
        return books.Select(MapToDto);
    }

    public async Task<BookDto?> GetBookByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        return book is null ? null : MapToDto(book);
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return await GetAllBooksAsync();

        var books = await _bookRepository.SearchAsync(query.Trim());
        return books.Select(MapToDto);
    }

    public async Task<BookDto> AddBookAsync(CreateBookDto dto)
    {
        ValidateBookDto(dto);

        var book = new Book
        {
            Title = dto.Title.Trim(),
            Isbn = dto.Isbn.Trim(),
            Description = dto.Description.Trim(),
            PublicationYear = dto.PublicationYear,
            PageCount = dto.PageCount,
            ContentUrl = dto.ContentUrl.Trim(),
            RequiresSubscription = dto.RequiresSubscription,
            AuthorId = dto.AuthorId,
            GenreId = dto.GenreId
        };

        await _bookRepository.AddAsync(book);
        return MapToDto(book);
    }

    public async Task<bool> UpdateBookAsync(int id, CreateBookDto dto)
    {
        ValidateBookDto(dto);

        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.Title = dto.Title.Trim();
        existing.Isbn = dto.Isbn.Trim();
        existing.Description = dto.Description.Trim();
        existing.PublicationYear = dto.PublicationYear;
        existing.PageCount = dto.PageCount;
        existing.ContentUrl = dto.ContentUrl.Trim();
        existing.RequiresSubscription = dto.RequiresSubscription;
        existing.AuthorId = dto.AuthorId;
        existing.GenreId = dto.GenreId;

        await _bookRepository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteBookAsync(int id)
    {
        var existing = await _bookRepository.GetByIdAsync(id);
        if (existing is null) return false;

        await _bookRepository.DeleteAsync(id);
        return true;
    }

    public async Task<BookReadAccessResultDto> RequestBookReadingAsync(int userId, int bookId)
    {
        var book = await _bookRepository.GetByIdAsync(bookId);
        if (book is null)
        {
            return new BookReadAccessResultDto(
                HasAccess: false,
                Message: "Книгу з вказаним ідентифікатором не знайдено.",
                ContentUrl: null,
                LastReadPage: 0,
                CompletionPercentage: 0);
        }

        if (book.RequiresSubscription)
        {
            var activeSub = await _subscriptionRepository.GetActiveByUserIdAsync(userId);
            var hasValidPaidPlan = activeSub is not null
                && activeSub.IsCurrentlyActive(DateTime.UtcNow)
                && activeSub.PlanType != SubscriptionPlanType.Free;

            if (!hasValidPaidPlan)
            {
                return new BookReadAccessResultDto(
                    HasAccess: false,
                    Message: "Для читання цієї книги необхідна активна платна підписка (Standard або Premium).",
                    ContentUrl: null,
                    LastReadPage: 0,
                    CompletionPercentage: 0);
            }
        }

        var progress = await _progressRepository.GetByUserAndBookAsync(userId, bookId);
        var lastPage = progress?.CurrentPage ?? 0;
        var percentage = progress?.GetCompletionPercentage(book.PageCount) ?? 0;

        return new BookReadAccessResultDto(
            HasAccess: true,
            Message: "Доступ до читання книги надано.",
            ContentUrl: book.ContentUrl,
            LastReadPage: lastPage,
            CompletionPercentage: percentage);
    }

    public async Task<double> UpdateReadingProgressAsync(UpdateReadingProgressDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(dto.BookId)
            ?? throw new KeyNotFoundException($"Книгу з Id={dto.BookId} не знайдено.");

        if (dto.CurrentPage < 0 || dto.CurrentPage > book.PageCount)
            throw new ArgumentOutOfRangeException(
                nameof(dto.CurrentPage),
                $"Номер сторінки має бути в межах від 0 до {book.PageCount}.");

        var progress = new ReadingProgress
        {
            UserId = dto.UserId,
            BookId = dto.BookId,
            CurrentPage = dto.CurrentPage,
            LastReadAt = DateTime.UtcNow
        };

        await _progressRepository.UpsertAsync(progress);
        return progress.GetCompletionPercentage(book.PageCount);
    }

    private static void ValidateBookDto(CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            throw new ArgumentException("Назва книги не може бути порожньою.", nameof(dto));

        if (dto.PageCount <= 0)
            throw new ArgumentException("Кількість сторінок має бути більшою за нуль.", nameof(dto));

        if (dto.PublicationYear < 1450 || dto.PublicationYear > DateTime.UtcNow.Year + 1)
            throw new ArgumentException("Некоректний рік публікації книги.", nameof(dto));
    }

    private static BookDto MapToDto(Book book) => new(
        book.Id,
        book.Title,
        book.Isbn,
        book.Description,
        book.PublicationYear,
        book.PageCount,
        book.RequiresSubscription,
        book.AuthorId,
        book.Author?.FullName,
        book.GenreId,
        book.Genre?.Name);
}
