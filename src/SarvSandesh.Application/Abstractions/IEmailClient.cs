using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Application.Abstractions
{
    public interface IEmailClient
    {
        Task<IEnumerable<EmailMessage>> FetchEmailsAsync(int maxCount = 10);
    }
}