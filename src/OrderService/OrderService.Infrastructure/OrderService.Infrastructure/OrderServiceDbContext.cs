using Microsoft.EntityFrameworkCore;
using OrderService.Domain;
using Shared.Infrastructure;

namespace OrderService.Infrastructure;

public class OrderServiceDbContext(DbContextOptions<OrderServiceDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<UserReference> UserReferences { get; set; }
    public DbSet<ProductReference> ProductReferences { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.AddOutbox();

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.UserReferenceId).IsRequired();
            entity.Property(o => o.CreatedAt).IsRequired();
            entity.Property(o => o.Status).IsRequired();

            entity.HasMany(o => o.Items)
                .WithOne() // bez navigace zpět
                .HasForeignKey("OrderId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<UserReference>()
                .WithMany() // UserReference nemá kolekci Orders
                .HasForeignKey(o => o.UserReferenceId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict); // neodstranit snapshot při smazání Order
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.ProductReferenceId).IsRequired();
            entity.Property(o => o.Quantity).IsRequired();
            entity.Property(o => o.Price).HasColumnType("decimal(18,2)").IsRequired();
        });

        //Reference entities which are synchronized via messaging
        modelBuilder.Entity<UserReference>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FullName).IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<ProductReference>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Price).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(u => u.CreatedAt).IsRequired();
        });
    }
}