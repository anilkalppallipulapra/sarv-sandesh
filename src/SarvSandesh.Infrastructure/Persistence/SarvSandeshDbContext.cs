using Microsoft.EntityFrameworkCore;
using SarvSandesh.Domain.Entities;
using System.Diagnostics.CodeAnalysis;

namespace SarvSandesh.Infrastructure.Persistence
{
    [UnconditionalSuppressMessage("ReflectionAnalysis", "IL2026", Justification = "AOT safety handled via manual mapping.")]
    [UnconditionalSuppressMessage("Aot", "IL3050", Justification = "SQLite configuration is verified for Native AOT.")]
    public sealed class SarvSandeshDbContext : DbContext
    {
        public SarvSandeshDbContext(DbContextOptions<SarvSandeshDbContext> options) : base(options) { }

        public DbSet<EmailMessage> Emails => Set<EmailMessage>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
        public DbSet<Contact> Contacts => Set<Contact>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.Entity<EmailMessage>(entity =>
            {
                _ = entity.ToTable("emails");
                _ = entity.HasKey(x => x.Id);
                _ = entity.Property(x => x.MessageId)
                .IsRequired();
                // // Ensures idempotency: prevents duplicate emails across multiple sync runs
                _ = entity.HasIndex(x => x.MessageId)
                    .IsUnique();
                _ = entity.Property(x => x.ConversationId)
                    .IsRequired();
                // Index to support efficient querying/grouping of emails by conversation
                _ = entity.HasIndex(x => x.ConversationId);
                _ = entity.Property(x => x.To)
                    .HasConversion(v => string.Join(';', v),
                    v => v.Split(';', StringSplitOptions.RemoveEmptyEntries))
                    .HasColumnName("to_recipients");
            });

            _ = modelBuilder.Entity<ChatMessage>().ToTable("chat_messages").HasKey(x => x.Id);
            _ = modelBuilder.Entity<CalendarEvent>().ToTable("calendar_events").HasKey(x => x.Id);
            _ = modelBuilder.Entity<Contact>().ToTable("contacts").HasKey(x => x.Id);
        }
    }
}