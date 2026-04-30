namespace SarvSandesh.Domain.Entities;

public sealed record Contact(
    Guid Id,
    string DisplayName,
    string PrimaryEmail,
    string? PrimaryJid,
    DateTimeOffset LastUpdatedAtUtc);
