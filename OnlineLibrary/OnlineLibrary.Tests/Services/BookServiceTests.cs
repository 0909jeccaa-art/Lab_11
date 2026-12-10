using Moq;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Services;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Tests.Services;

/// <summary>
/// Модульні тести для сервісу бізнес-логіки BookService.
/// </summary>
public class BookServiceTests
{
    private readonly Mock<IBookRepository> _bookRepoMock = new();
    private readonly Mock<ISubscriptionRepository> _subscriptionRepoMock = new();
    private readonly Mock<IReadingProgressRepository> _progressRepoMock = new();
    private readonly BookService _bookService;

    public BookServiceTests()
    {
        _bookService = new BookService(
            _bookRepoMock.Object,
            _subscriptionRepoMock.Object,
            _progressRepoMock.Object);
    }

    [Fact]
    public async Task RequestBookReadingAsync_ShouldAllowAccess_WhenBookIsFree()
    {
        var book = new Book
        {
            Id = 1,
            Title = "Захар Беркут",
            PageCount = 240,
            ContentUrl = "/storage/books/zakhar-berkut.epub",
            RequiresSubscription = false
        };

        _bookRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(book);
        _progressRepoMock.Setup(r => r.GetByUserAndBookAsync(10, 1))
            .ReturnsAsync((ReadingProgress?)null);

        var result = await _bookService.RequestBookReadingAsync(userId: 10, bookId: 1);

        Assert.True(result.HasAccess);
        Assert.Equal("/storage/books/zakhar-berkut.epub", result.ContentUrl);
        Assert.Equal(0, result.LastReadPage);
    }

    [Fact]
    public async Task RequestBookReadingAsync_ShouldDenyAccess_WhenBookRequiresSubscriptionAndUserHasNone()
    {
        var book = new Book
        {
            Id = 3,
            Title = "Чиста архітектура",
            PageCount = 432,
            ContentUrl = "/storage/books/clean-architecture.epub",
            RequiresSubscription = true
        };

        _bookRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(book);
        _subscriptionRepoMock.Setup(r => r.GetActiveByUserIdAsync(10))
            .ReturnsAsync((Subscription?)null);

        var result = await _bookService.RequestBookReadingAsync(userId: 10, bookId: 3);

        Assert.False(result.HasAccess);
        Assert.Null(result.ContentUrl);
    }

    [Fact]
    public async Task RequestBookReadingAsync_ShouldAllowAccessAndReturnProgress_WhenUserHasActivePaidSubscription()
    {
        var book = new Book
        {
            Id = 3,
            Title = "Чиста архітектура",
            PageCount = 400,
            ContentUrl = "/storage/books/clean-architecture.epub",
            RequiresSubscription = true
        };

        var subscription = new Subscription
        {
            Id = 1,
            UserId = 10,
            PlanType = SubscriptionPlanType.Premium,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddDays(25)
        };

        var progress = new ReadingProgress
        {
            UserId = 10,
            BookId = 3,
            CurrentPage = 100
        };

        _bookRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(book);
        _subscriptionRepoMock.Setup(r => r.GetActiveByUserIdAsync(10)).ReturnsAsync(subscription);
        _progressRepoMock.Setup(r => r.GetByUserAndBookAsync(10, 3)).ReturnsAsync(progress);

        var result = await _bookService.RequestBookReadingAsync(userId: 10, bookId: 3);

        Assert.True(result.HasAccess);
        Assert.Equal(100, result.LastReadPage);
        Assert.Equal(25.0, result.CompletionPercentage);
    }

    [Fact]
    public async Task UpdateReadingProgressAsync_ShouldThrow_WhenPageExceedsTotalPages()
    {
        var book = new Book { Id = 1, Title = "Лісова пісня", PageCount = 160 };
        _bookRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(book);

        var dto = new UpdateReadingProgressDto(UserId: 10, BookId: 1, CurrentPage: 200);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _bookService.UpdateReadingProgressAsync(dto));
    }

    [Fact]
    public async Task AddBookAsync_ShouldThrow_WhenTitleIsEmpty()
    {
        var dto = new CreateBookDto("", "978-000", "Опис", 2024, 150, "/book.epub", false, 1, 1);

        await Assert.ThrowsAsync<ArgumentException>(() => _bookService.AddBookAsync(dto));
    }
}
