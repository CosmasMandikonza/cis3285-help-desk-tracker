using System.Text.Json;
using HelpDeskTracker.Models;

namespace HelpDeskTracker.Storage;

// This class is responsible only for storing and retrieving tickets.
public sealed class JsonTicketRepository(string filePath) : ITicketRepository, IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    public async Task<IReadOnlyList<Ticket>> ListAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try { return await ReadAsync(cancellationToken); }
        finally { _gate.Release(); }
    }

    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var tickets = await ReadAsync(cancellationToken);
            if (tickets.Any(t => t.Id == ticket.Id)) throw new InvalidOperationException("Duplicate ticket ID.");
            tickets.Add(ticket);
            await WriteAsync(tickets, cancellationToken);
        }
        finally { _gate.Release(); }
    }

    public async Task<Ticket?> UpdateStatusAsync(Guid id, string status, CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var tickets = await ReadAsync(cancellationToken);
            int index = tickets.FindIndex(t => t.Id == id);
            if (index == -1) return null;
            Ticket updated = tickets[index] with { Status = status };
            tickets[index] = updated;
            await WriteAsync(tickets, cancellationToken);
            return updated;
        }
        finally { _gate.Release(); }
    }

    private async Task<List<Ticket>> ReadAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath)) return [];
        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<List<Ticket>>(stream, Options, cancellationToken) ?? [];
    }

    private async Task WriteAsync(List<Ticket> tickets, CancellationToken cancellationToken)
    {
        string fullPath = Path.GetFullPath(filePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        // Write a complete temporary file before replacing the persistent data.
        string temporaryPath = fullPath + ".tmp";
        try
        {
            await using (var stream = File.Create(temporaryPath))
                await JsonSerializer.SerializeAsync(stream, tickets, Options, cancellationToken);
            File.Move(temporaryPath, fullPath, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
        }
    }

    public void Dispose() => _gate.Dispose();
}
