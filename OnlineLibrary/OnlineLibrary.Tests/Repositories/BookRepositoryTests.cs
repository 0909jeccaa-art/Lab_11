using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Infrastructure.Data;
using OnlineLibrary.Infrastructure.Repositories;

namespace OnlineLibrary.Tests.Repositories;

/// <summary>
/// Інтеграційні / модульні тести репозиторію BookRepository з використанням EF Core InMemory.
/// </summary>
public class BookRepositoryTests
{
    private static LibraryDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new LibraryDbContext(options);
    }

    [Fact]
    public async Task AddAndGetByIdAsync_ShouldPersistBookWithAuthorAndGenre()
    {
        await using var context = CreateInMemoryContext();
        var author = new Author { FullName = "Іван Франко", Country = "Україна" };
        var genre = new Genre { Name = "Історична повість" };
        context.Authors.Add(author);
        context.Genres.Add(genre);
        await context.SaveChangesAsync();

        var repository = new BookRepository(context);
        var book = new Book
        {
            Title = "Захар Беркут",
            Isbn = "978-966-03-8211-4",
            Description = "Класика української літератури",
            PublicationYear = 1883,
            PageCount = 240,
            ContentUrl = "/storage/books/zakhar-berkut.epub",
            AuthorId = author.Id,
            GenreId = genre.Id
        };

        await repository.AddAsync(book);
        var loaded = await repository.GetByIdAsync(book.Id);

        Assert.NotNull(loaded);
        Assert.Equal("Захар Беркут", loaded.Title);
        Assert.Equal("Іван Франко", loaded.Author?.FullName);
        Assert.Equal("Історична повість", loaded.Genre?.Name);
    }

    [Fact]
    public async Task SearchAsync_ShouldFindBooksByTitleOrAuthor()
    {
        await using var context = CreateInMemoryContext();
        await LibraryDbInitializer.SeedAsync(context);
        var repository = new BookRepository(context);

        var results = (await repository.SearchAsync("архітектура")).ToList();

        Assert.Single(results);
        Assert.Equal("Чиста архітектура", results[0].Title);
    }
}
