using DotNetEnv;
using System;
using System.Threading.Tasks;

namespace SarvSandesh.Runner;

class Program
{
    static async Task<int> Main(string[] args)
    {
        Env.Load(); // Load .env early

        if (args.Length == 0)
        {
            Console.WriteLine("No command provided.");
            Console.WriteLine("Available commands: sync-email");
            return 1;
        }

        var command = args[0].ToLower();

        try
        {
            switch (command)
            {
                case "sync-email":
                    await RunEmailSync();
                    break;

                default:
                    Console.WriteLine($"Unknown command: {command}");
                    return 1;
            }

            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("ERROR:");
            Console.WriteLine(ex.Message); // avoid dumping sensitive info
            return -1;
        }
    }

    private static async Task RunEmailSync()
    {
        Console.WriteLine("Starting Email Sync...");

        // Read environment variables
        string? host = Environment.GetEnvironmentVariable("EMAIL_HOST");
        string? portStr = Environment.GetEnvironmentVariable("EMAIL_PORT");
        string? username = Environment.GetEnvironmentVariable("EMAIL_USERNAME");
        string? password = Environment.GetEnvironmentVariable("EMAIL_PASSWORD");

        // Basic validation (fail fast, clear message)
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(portStr) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Missing required environment variables.");
            Console.WriteLine("Ensure EMAIL_HOST, EMAIL_PORT, EMAIL_USERNAME, EMAIL_PASSWORD are set in .env");
            return;
        }

        if (!int.TryParse(portStr, out int port))
        {
            Console.WriteLine("Invalid EMAIL_PORT value.");
            return;
        }

        // Proper wiring
        Application.Abstractions.IEmailClient emailClient =
            new Infrastructure.Email.MailKitEmailClient(
                host,
                port,
                username,
                password
            );

        Application.Abstractions.IEmailRepository repository =
            new Infrastructure.Persistence.InMemoryEmailRepository();

        var useCase = new Application.UseCases.SyncEmailUseCase(emailClient, repository);

        await useCase.ExecuteAsync();

        Console.WriteLine("Email Sync Completed.");
    }
}