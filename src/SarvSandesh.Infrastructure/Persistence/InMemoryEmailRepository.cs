using SarvSandesh.Application.Abstractions;
using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Infrastructure.Persistence
{
    public class InMemoryEmailRepository : IEmailRepository
    {
        private readonly List<EmailMessage> _store = new();

        public Task<bool> ExistsAsync(string messageId)
        {
            return Task.FromResult(_store.Any(e => e.MessageId == messageId));
        }

        public Task SaveAsync(EmailMessage email)
        {
            _store.Add(email);
            Console.WriteLine($"Saved: {email.Subject}");
            return Task.CompletedTask;
        }
    }
}