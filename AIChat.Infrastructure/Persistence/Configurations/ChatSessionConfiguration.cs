using AIChat.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIChat.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core table mapping for the ChatSession entity.
/// Separate configuration classes keep OnModelCreating() clean.
/// One class per entity — single responsibility.
/// </summary>
public sealed class ChatSessionConfiguration : IEntityTypeConfiguration<ChatSession>
{
    public void Configure(EntityTypeBuilder<ChatSession> builder)
    {
        builder.ToTable("ChatSessions");

        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.Title)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(cs => cs.StartedAtUtc)
            .IsRequired();

        builder.Property(cs => cs.UpdatedAtUtc)
            .IsRequired();

        // One ChatSession has many ChatMessages.
        // Cascade delete — removing a session removes all its messages.
        builder.HasMany(cs => cs.Messages)
            .WithOne()
            .HasForeignKey(m => m.ChatSessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>
/// EF Core table mapping for the ChatMessage entity.
/// </summary>
public sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("ChatMessages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Content)
            .IsRequired();

        builder.Property(m => m.TimestampUtc)
            .IsRequired();

        // Store the enum as a string ("User", "Assistant", "System")
        // rather than an integer. More readable in the DB and survives
        // enum reordering without data corruption.
        builder.Property(m => m.Role)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }
}
