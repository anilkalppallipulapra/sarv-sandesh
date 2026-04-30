namespace SarvSandesh.Domain.Entities;

public sealed record ChatMessage(
    Guid Id,
    string ConversationId,
    string SenderJid,
    string Body,
    DateTimeOffset SentAtUtc,
    bool IsIncoming);
