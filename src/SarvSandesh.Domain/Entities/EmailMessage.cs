namespace SarvSandesh.Domain.Entities
{
    public sealed record EmailMessage(
        Guid Id,
        string MessageId,
        string ConversationId,
        string ThreadId,
        string From,
        IReadOnlyList<string> To,
        string Subject,
        string BodyPreview,
        DateTimeOffset ReceivedAtUtc,
        bool IsRead,
        bool HasAttachments);
}
