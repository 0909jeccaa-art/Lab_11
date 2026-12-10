using OnlineLibrary.Domain.Entities;
using OnlineLibrary.Domain.Enums;

namespace OnlineLibrary.Infrastructure.Data;

/// <summary>
/// Початкове наповнення бази даних демонстраційними даними онлайн-бібліотеки.
/// </summary>
public static class LibraryDbInitializer
{
    public static async Task SeedAsync(LibraryDbContext context)
    {
        if (context.Books.Any())
            return;

        var authors = new[]
        {
            new Author { FullName = "Іван Франко", Country = "Україна", BirthYear = 1856, Biography = "Видатний український письменник, поет і науковець." },
            new Author { FullName = "Леся Українка", Country = "Україна", BirthYear = 1871, Biography = "Українська письменниця, драматургиня та перекладачка." },
            new Author { FullName = "Роберт Мартін", Country = "США", BirthYear = 1952, Biography = "Інженер-програміст та автор книг із чистої архітектури ПЗ." }
        };

        var genres = new[]
        {
            new Genre { Name = "Українська класика", Description = "Твори класичної української літератури." },
            new Genre { Name = "Технічна література", Description = "Книги з програмування та інженерії програмного забезпечення." }
        };

        var users = new[]
        {
            new User { FullName = "Олександр Коваленко", Email = "o.kovalenko@library.ua" },
            new User { FullName = "Марія Шевченко", Email = "m.shevchenko@library.ua" }
        };

        await context.Authors.AddRangeAsync(authors);
        await context.Genres.AddRangeAsync(genres);
        await context.Users.AddRangeAsync(users);
        await context.SaveChangesAsync();

        var books = new[]
        {
            new Book
            {
                Title = "Захар Беркут",
                Isbn = "978-966-03-8211-4",
                Description = "Історична повість про боротьбу тухольської громади за свободу.",
                PublicationYear = 1883,
                PageCount = 240,
                ContentUrl = "/storage/books/zakhar-berkut.epub",
                RequiresSubscription = false,
                AuthorId = authors[0].Id,
                GenreId = genres[0].Id
            },
            new Book
            {
                Title = "Лісова пісня",
                Isbn = "978-966-03-7540-6",
                Description = "Драма-феєрія про гармонію людини й природи.",
                PublicationYear = 1911,
                PageCount = 160,
                ContentUrl = "/storage/books/lisova-pisnia.epub",
                RequiresSubscription = false,
                AuthorId = authors[1].Id,
                GenreId = genres[0].Id
            },
            new Book
            {
                Title = "Чиста архітектура",
                Isbn = "978-617-7543-81-6",
                Description = "Мистецтво розробки програмного забезпечення та багатошарових систем.",
                PublicationYear = 2017,
                PageCount = 432,
                ContentUrl = "/storage/books/clean-architecture.epub",
                RequiresSubscription = true,
                AuthorId = authors[2].Id,
                GenreId = genres[1].Id
            }
        };

        await context.Books.AddRangeAsync(books);
        await context.SaveChangesAsync();

        var subscription = new Subscription
        {
            UserId = users[0].Id,
            PlanType = SubscriptionPlanType.Premium,
            Status = SubscriptionStatus.Active,
            StartDate = DateTime.UtcNow.AddDays(-5),
            EndDate = DateTime.UtcNow.AddMonths(1),
            Price = 349m
        };

        await context.Subscriptions.AddAsync(subscription);
        await context.SaveChangesAsync();
    }
}
