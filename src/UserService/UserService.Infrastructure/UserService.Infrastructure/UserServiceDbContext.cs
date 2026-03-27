using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure;
using UserService.Domain;

namespace UserService.Infrastructure;

public class UserServiceDbContext(DbContextOptions<UserServiceDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    // při inicializaci DbContextu, dříve nastavení connection stringu, nyní v při startu aplikace
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddOutbox();

        modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.FirstName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.LastName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Email);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(1500);

                entity.Property<byte[]>("RowVersion")
                    .IsRowVersion()
                    .IsRequired();

                entity.HasIndex(u => u.Email)
                    .IsUnique();
            }
        );
    }
}