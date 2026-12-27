namespace HelpDeskTracker.Models;

public sealed record Ticket(Guid Id, string Title, string Description, string Priority,
    string Status, DateTimeOffset CreatedAt);

public sealed record CreateTicketRequest(string? Title, string? Description, string? Priority);
public sealed record UpdateTicketRequest(string? Status);
