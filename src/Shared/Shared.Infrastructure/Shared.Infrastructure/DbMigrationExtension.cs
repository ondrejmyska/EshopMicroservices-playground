using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace OrderService.Infrastructure;

public static class DbMigrationExtension
{
    public static void MigrateDatabase<TDbContext, TBootstrapProgram>(this IServiceProvider serviceProvider) where TDbContext : DbContext
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<TBootstrapProgram>>();
        try
        {
            logger.LogInformation("Database migrating...");
            dbContext.Database.Migrate();
            logger.LogInformation("Database Migrated");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while migrating the database.");
            throw; // můžeš případně selhání ignorovat nebo zastavit aplikaci
        }
    }
}