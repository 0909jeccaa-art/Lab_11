namespace OnlineLibrary.Domain.Entities;

/// <summary>
/// Сутність автора літературних творів.
/// </summary>
public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public int? BirthYear { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
