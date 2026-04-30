using SarvSandesh.Application.Abstractions;

namespace SarvSandesh.Application.UseCases
{
    public class SyncEmailUseCase
    {
        private readonly IEmailClient _emailClient;
        private readonly IEmailRepository _repository;

        public SyncEmailUseCase(IEmailClient emailClient, IEmailRepository repository)
        {
            _emailClient = emailClient;
            _repository = repository;
        }

        public async Task ExecuteAsync()
        {
            var emails = await _emailClient.FetchEmailsAsync();

            foreach (var email in emails)
            {
                if (await _repository.ExistsAsync(email.MessageId))
                    continue;

                Console.WriteLine($"Fetched: {email.Subject}");
                await _repository.SaveAsync(email);
            }
        }
    }
}