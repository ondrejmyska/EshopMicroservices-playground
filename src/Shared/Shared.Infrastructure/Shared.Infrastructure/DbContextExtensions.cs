using Microsoft.EntityFrameworkCore;

namespace Shared.Infrastructure;

public static class DbContextExtensions
{
    /// <summary>
    /// Přidá OutboxEvent DbSet do vašeho DbContextu.
    /// </summary>
    public static void AddOutbox(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OutboxEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Data)
                .IsRequired();

            entity.Property(e => e.OccurredOn)
                .IsRequired();

            entity.Property(e => e.Processed)
                .IsRequired()
                .HasDefaultValue(false);

            entity.ToTable("OutboxEvents");
        });
    }
}