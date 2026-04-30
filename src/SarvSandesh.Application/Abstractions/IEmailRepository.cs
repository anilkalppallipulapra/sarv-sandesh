using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Application.Abstractions
{
    public interface IEmailRepository
    {
        Task SaveAsync(EmailMessage email);
        Task<bool> ExistsAsync(string messageId);
    }
}