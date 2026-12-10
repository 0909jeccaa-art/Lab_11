using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLibrary.Domain.Entities;

namespace OnlineLibrary.Infrastructure.Data.Configurations;

/// <summary>
/// Fluent API конфігурація сутності ReadingProgress для EF Core.
/// </summary>
public class ReadingProgressConfiguration : IEntityTypeConfiguration<ReadingProgress>
{
    public void Configure(EntityTypeBuilder<ReadingProgress> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasIndex(p => new { p.UserId, p.BookId })
            .IsUnique();

        builder.HasOne(p => p.User)
            .WithMany(u => u.ReadingProgresses)
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.Book)
            .WithMany(b => b.ReadingProgresses)
            .HasForeignKey(p => p.BookId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
