using MailKit;
using MailKit.Net.Imap;
using MimeKit;
using SarvSandesh.Application.Abstractions;
using SarvSandesh.Domain.Entities;

namespace SarvSandesh.Infrastructure.Email
{
    public class MailKitEmailClient : IEmailClient
    {
        private readonly string _host;
        private readonly int _port;
        private readonly string _username;
        private readonly string _password;

        public MailKitEmailClient(string host, int port, string username, string password)
        {
            _host = host;
            _port = port;
            _username = username;
            _password = password;
        }

        public async Task<IEnumerable<EmailMessage>> FetchEmailsAsync(int maxCount = 10)
        {
            using var client = new ImapClient();

            await client.ConnectAsync(_host, _port, true);
            await client.AuthenticateAsync(_username, _password);

            var inbox = client.Inbox ?? throw new InvalidOperationException("Inbox not available.");
            await inbox.OpenAsync(FolderAccess.ReadOnly);

            var total = inbox.Count;
            var start = Math.Max(0, total - maxCount);

            var emails = new List<EmailMessage>();

            for (int i = start; i < total; i++)
            {
                var message = await inbox.GetMessageAsync(i);

                var from = message.From?.Mailboxes.FirstOrDefault()?.Address
                           ?? "(Unknown Sender)";

                var to = message.To?.Mailboxes.Select(m => m.Address).ToList()
                         ?? new List<string>();

                var subject = message.Subject ?? "(No Subject)";

                var bodyPreview = message.TextBody ??
                                  message.HtmlBody ??
                                  string.Empty;

                var messageId = message.MessageId ?? Guid.NewGuid().ToString();

                // Conversation grouping:
                // If the email is a reply, use In-Reply-To header as conversation root.
                // Otherwise, treat this email as the start of a new conversation.
                string conversationId =
                    !string.IsNullOrWhiteSpace(message.InReplyTo)
                        ? message.InReplyTo
                        : messageId;

                // Temporary thread id (will improve later)
                var threadId = messageId;

                var date = message.Date != default
                    ? message.Date
                    : DateTimeOffset.UtcNow;

                emails.Add(new EmailMessage(
                    Id: Guid.NewGuid(),
                    MessageId: messageId,
                    ConversationId: conversationId, 
                    ThreadId: threadId,
                    From: from,
                    To: to,
                    Subject: subject,
                    BodyPreview: bodyPreview.Length > 200
                        ? bodyPreview.Substring(0, 200)
                        : bodyPreview,
                    ReceivedAtUtc: date,
                    IsRead: false,
                    HasAttachments: message.Attachments.Any()
                ));
            }

            await client.DisconnectAsync(true);

            return emails
                .OrderByDescending(e => e.ReceivedAtUtc)
                .ToList();
        }
    }
}