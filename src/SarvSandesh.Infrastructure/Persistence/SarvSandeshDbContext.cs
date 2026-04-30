using Microsoft.EntityFrameworkCore;
using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Infrastructure.Persistence;

public sealed class SarvSandeshDbContext(DbContextOptions<SarvSandeshDbContext> options) : DbContext(options)
{
    public DbSet<Email> Emails => Set<Email>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<Contact> Contacts => Set<Contact>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Email>(entity =>
        {
            entity.ToTable("emails");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.To)
                .HasConversion(v => string.Join(';', v), v => v.Split(';', StringSplitOptions.RemoveEmptyEntries))
                .HasColumnName("to_recipients");
        });

        modelBuilder.Entity<ChatMessage>().ToTable("chat_messages").HasKey(x => x.Id);
        modelBuilder.Entity<CalendarEvent>().ToTable("calendar_events").HasKey(x => x.Id);
        modelBuilder.Entity<Contact>().ToTable("contacts").HasKey(x => x.Id);
    }
}
