namespace SarvSandesh.Domain.Entities;

public sealed record Email(
    Guid Id,
    string MessageId,
    string ThreadId,
    string From,
    IReadOnlyList<string> To,
    string Subject,
    string BodyPreview,
    DateTimeOffset ReceivedAtUtc,
    bool IsRead,
    bool HasAttachments);
