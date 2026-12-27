using HelpDeskTracker.Models;

namespace HelpDeskTracker.Storage;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);
    Task<Ticket?> UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default);
}
