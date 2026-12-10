using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API конфігурація сутності Book для EF Core.
/// </summary>
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(b => b.Isbn)
            .IsRequired()
            .HasMaxLength(32);

        builder.HasIndex(b => b.Isbn)
            .IsUnique();

        builder.Property(b => b.Description)
            .HasMaxLength(2000);

        builder.Property(b => b.ContentUrl)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Genre)
            .WithMany(g => g.Books)
            .HasForeignKey(b => b.GenreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
