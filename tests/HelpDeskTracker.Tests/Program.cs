using HelpDeskTracker.Models;
using HelpDeskTracker.Services;
using HelpDeskTracker.Storage;

string folder = Path.Combine(Path.GetTempPath(), "ticket-test-" + Guid.NewGuid());
string path = Path.Combine(folder, "tickets.json");
int passed = 0;
try
{
    using var repository = new JsonTicketRepository(path);
    var service = new TicketService(repository);
    Check((await service.ListAsync()).Count == 0, "Empty repository");
    await Reject(() => service.CreateAsync(new(" ", "Details", "Normal")), "Reject blank title");
    await Reject(() => service.CreateAsync(new("Example", "Details", "Invalid")), "Reject invalid priority");
    var ticket = await service.CreateAsync(new(" Wi-Fi issue ", "Demo request", "high"));
    Check(ticket.Title == "Wi-Fi issue" && ticket.Priority == "High" && ticket.Status == "Open", "Create a normalized open ticket");
    Check((await service.ListAsync()).Single().Id == ticket.Id, "List the created ticket");
    var updated = await service.UpdateStatusAsync(ticket.Id, "Resolved");
    Check(updated?.Status == "Resolved", "Update status");
    await Reject(() => service.UpdateStatusAsync(ticket.Id, "Closed"), "Reject invalid status");
    Check(await service.UpdateStatusAsync(Guid.NewGuid(), "Open") is null, "Missing ticket returns null");
    using var reopened = new JsonTicketRepository(path);
    Check((await reopened.ListAsync()).Single().Status == "Resolved", "Persist across repository instances");
    Console.WriteLine($"{passed} checks passed.");
}
finally { if (Directory.Exists(folder)) Directory.Delete(folder, true); }

void Check(bool condition, string name)
{
    if (!condition) throw new Exception($"FAIL: {name}");
    passed++; Console.WriteLine($"PASS: {name}");
}
async Task Reject(Func<Task> action, string name)
{
    bool rejected = false;
    try { await action(); } catch (ArgumentException) { rejected = true; }
    Check(rejected, name);
}
