using AIChat.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ChatAppwithAI.Extensions;

/// <summary>
/// Extension methods for WebApplication startup tasks.
/// Migration logic lives here rather than in Infrastructure because
/// WebApplication is only available in the web project (Microsoft.NET.Sdk.Web).
/// Infrastructure is a plain class library and cannot reference it.
/// </summary>
public static class MigrationExtensions
{
    /// <summary>
    /// Applies any pending EF Core migrations at startup.
    ///
    /// When to use:
    ///   - Development: convenient auto-migration on startup.
    ///   - Production: remove this call. Run "dotnet ef database update"
    ///     as a separate deployment step to avoid race conditions in scaled
    ///     deployments where multiple instances start simultaneously.
    /// </summary>
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope  = app.Services.CreateScope();
        var db     = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            var pending = (await db.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation(
                    "Applying {Count} pending EF Core migration(s): {Migrations}",
                    pending.Count,
                    string.Join(", ", pending));

                await db.Database.MigrateAsync();
                logger.LogInformation("EF Core migrations applied successfully.");
            }
            else
            {
                logger.LogDebug("No pending EF Core migrations.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying EF Core migrations.");
            throw; // Re-throw to prevent startup with a broken DB schema.
        }
    }
}
