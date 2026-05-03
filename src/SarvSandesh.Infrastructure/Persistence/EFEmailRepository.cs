using Microsoft.EntityFrameworkCore;
using SarvSandesh.Application.Abstractions;
using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Infrastructure.Persistence
{
    public class EfEmailRepository : IEmailRepository
    {
        private readonly SarvSandeshDbContext _db;

        public EfEmailRepository(SarvSandeshDbContext db)
        {
            _db = db;
        }

        public async Task<bool> ExistsAsync(string messageId)
        {
            return await _db.Emails
                .AnyAsync(e => e.MessageId == messageId);
        }

        public async Task SaveAsync(EmailMessage email)
        {
            _db.Emails.Add(email);
            await _db.SaveChangesAsync();

            Console.WriteLine($"Saved: {email.Subject}");
        }
    }
}
