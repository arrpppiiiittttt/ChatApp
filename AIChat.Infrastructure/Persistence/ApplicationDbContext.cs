using AIChat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AIChat.Infrastructure.Persistence;

/// <summary>
/// The EF Core DbContext for the AIChat application.
///
/// Responsibilities:
///   - Maps domain entities to SQL Server tables via IEntityTypeConfiguration classes.
///   - Intercepts SaveChanges to auto-set audit timestamps (TimestampUtc, StartedAtUtc, UpdatedAtUtc).
///
/// Why audit in SaveChanges?
///   The domain entities own their audit fields as private-set properties.
///   Rather than requiring every caller to set timestamps, the DbContext intercepts
///   every save and sets them centrally. This is the standard EF Core pattern for
///   audit fields and keeps domain logic free of infrastructure concerns.
///
/// Lives in Infrastructure. The Application layer never references this class
/// directly — it communicates only through repository interfaces.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // ── DbSets ────────────────────────────────────────────────────────────────
    public DbSet<User>        Users        => Set<User>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();

    // ── Model Configuration ───────────────────────────────────────────────────
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Scans this assembly for all IEntityTypeConfiguration<T> implementations.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    // ── Audit Timestamps ──────────────────────────────────────────────────────
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            switch (entry.Entity)
            {
                case ChatSession session when entry.State == EntityState.Added:
                    // Use EF Core's Entry API to set private-set properties.
                    // This does NOT require InternalsVisibleTo or public setters.
                    entry.Property(nameof(ChatSession.StartedAtUtc)).CurrentValue = now;
                    entry.Property(nameof(ChatSession.UpdatedAtUtc)).CurrentValue = now;
                    break;

                case ChatSession when entry.State == EntityState.Modified:
                    entry.Property(nameof(ChatSession.UpdatedAtUtc)).CurrentValue = now;
                    break;

                case ChatMessage when entry.State == EntityState.Added:
                    entry.Property(nameof(ChatMessage.TimestampUtc)).CurrentValue = now;
                    break;

                case User when entry.State == EntityState.Added:
                    entry.Property(nameof(User.CreatedAtUtc)).CurrentValue = now;
                    break;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
