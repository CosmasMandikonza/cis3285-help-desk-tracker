using HelpDeskTracker.Models;
using HelpDeskTracker.Storage;

namespace HelpDeskTracker.Services;

// Business rules belong here, rather than in the UI or JSON storage.
public sealed class TicketService(ITicketRepository repository)
{
    private static readonly string[] Priorities = ["Low", "Normal", "High"];
    private static readonly string[] Statuses = ["Open", "In Progress", "Resolved"];

    public async Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default)
    {
        var tickets = await repository.ListAsync(cancellationToken);
        return tickets.OrderByDescending(t => t.CreatedAt).ToList();
    }

    public async Task<Ticket> CreateAsync(CreateTicketRequest request, CancellationToken cancellationToken = default)
    {
        string title = request.Title?.Trim() ?? "";
        string description = request.Description?.Trim() ?? "";
        if (title.Length is < 1 or > 100) throw new ArgumentException("Title must contain 1–100 characters.");
        if (description.Length is < 1 or > 500) throw new ArgumentException("Description must contain 1–500 characters.");
        string priority = Priorities.FirstOrDefault(p => p.Equals(request.Priority, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Priority must be Low, Normal, or High.");
        var ticket = new Ticket(Guid.NewGuid(), title, description, priority, "Open", DateTimeOffset.UtcNow);
        await repository.AddAsync(ticket, cancellationToken);
        return ticket;
    }

    public async Task<Ticket?> UpdateStatusAsync(Guid id, string? status, CancellationToken cancellationToken = default)
    {
        string value = Statuses.FirstOrDefault(s => s.Equals(status, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Status must be Open, In Progress, or Resolved.");
        return await repository.UpdateStatusAsync(id, value, cancellationToken);
    }
}
