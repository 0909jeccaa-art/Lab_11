using Moq;
using OnlineLibrary.Application.DTOs;
using OnlineLibrary.Application.Services;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Interfaces;

namespace OnlineLibrary.Tests.Services;

/// <summary>
/// Модульні тести для сервісу обговорень та відгуків DiscussionService.
/// </summary>
public class DiscussionServiceTests
{
    private readonly Mock<IReviewRepository> _reviewRepoMock = new();
    private readonly Mock<IBookRepository> _bookRepoMock = new();
    private readonly DiscussionService _discussionService;

    public DiscussionServiceTests()
    {
        _discussionService = new DiscussionService(_reviewRepoMock.Object, _bookRepoMock.Object);
    }

    [Fact]
    public async Task AddReviewOrReplyAsync_ShouldCreateReview_WhenRatingIsValid()
    {
        _bookRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Book { Id = 1, Title = "Захар Беркут" });

        var dto = new CreateReviewDto(BookId: 1, UserId: 2, Rating: 5, Comment: "Чудова історична повість!");
        var result = await _discussionService.AddReviewOrReplyAsync(dto);

        Assert.Equal(5, result.Rating);
        Assert.Equal("Чудова історична повість!", result.Comment);
        _reviewRepoMock.Verify(r => r.AddAsync(It.IsAny<BookReview>()), Times.Once);
    }

    [Fact]
    public async Task AddReviewOrReplyAsync_ShouldThrow_WhenRootReviewHasNoRating()
    {
        _bookRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Book { Id = 1, Title = "Захар Беркут" });

        var dto = new CreateReviewDto(BookId: 1, UserId: 2, Rating: null, Comment: "Відгук без оцінки");

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _discussionService.AddReviewOrReplyAsync(dto));
    }

    [Fact]
    public async Task GetAverageRatingAsync_ShouldCalculateRoundedAverage()
    {
        var reviews = new List<BookReview>
        {
            new() { Id = 1, BookId = 1, Rating = 5, Comment = "Відмінно" },
            new() { Id = 2, BookId = 1, Rating = 4, Comment = "Добре" },
            new() { Id = 3, BookId = 1, Rating = null, Comment = "Погоджуюся!", ParentReviewId = 1 }
        };

        _reviewRepoMock.Setup(r => r.GetByBookIdAsync(1)).ReturnsAsync(reviews);

        var average = await _discussionService.GetAverageRatingAsync(1);

        Assert.Equal(4.5, average);
    }
}
