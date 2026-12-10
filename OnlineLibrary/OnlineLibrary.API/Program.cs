using Microsoft.EntityFrameworkCore;
using OnlineLibrary.Application.Interfaces;
using OnlineLibrary.Application.Services;
using OnlineLibrary.Domain.Interfaces;
using OnlineLibrary.Infrastructure.Data;
using OnlineLibrary.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// 1. Налаштування рівня доступу до даних (Infrastructure / DAL)
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase", true);
if (useInMemory)
{
    builder.Services.AddDbContext<LibraryDbContext>(options =>
        options.UseInMemoryDatabase("OnlineLibraryDb"));
}
else
{
    builder.Services.AddDbContext<LibraryDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}

// 2. Реєстрація репозиторіїв у DI-контейнері (Domain -> Infrastructure)
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IReadingProgressRepository, ReadingProgressRepository>();

// 3. Реєстрація сервісів бізнес-логіки у DI-контейнері (Application / BLL)
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IDiscussionService, DiscussionService>();

// 4. Налаштування рівня представлення (Presentation / API)
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Ініціалізація демонстраційних даних при використанні InMemory БД
if (useInMemory)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    await LibraryDbInitializer.SeedAsync(dbContext);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
