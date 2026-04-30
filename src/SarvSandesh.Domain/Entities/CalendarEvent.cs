namespace SarvSandesh.Domain.Entities;

public sealed record CalendarEvent(
    Guid Id,
    string ExternalId,
    string CalendarId,
    string Title,
    string? Description,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    string TimeZoneId,
    string Location);
