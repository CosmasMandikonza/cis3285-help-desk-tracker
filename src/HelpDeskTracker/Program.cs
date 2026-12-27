using HelpDeskTracker.Models;
using HelpDeskTracker.Services;
using HelpDeskTracker.Storage;

var builder = WebApplication.CreateBuilder(args);
string dataPath = builder.Configuration["TicketFile"] ?? Path.Combine(builder.Environment.ContentRootPath, "data", "tickets.json");
builder.Services.AddSingleton<ITicketRepository>(_ => new JsonTicketRepository(dataPath));
builder.Services.AddScoped<TicketService>();
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/tickets", async (TicketService service, CancellationToken cancellationToken) =>
    Results.Ok(await service.ListAsync(cancellationToken)));

app.MapPost("/api/tickets", async (CreateTicketRequest request, TicketService service, CancellationToken cancellationToken) =>
{
    try
    {
        var ticket = await service.CreateAsync(request, cancellationToken);
        return Results.Created($"/api/tickets/{ticket.Id}", ticket);
    }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.MapGet("/api/tickets/{id:guid}", async (Guid id, TicketService service, CancellationToken cancellationToken) =>
{
    var ticket = (await service.ListAsync(cancellationToken)).FirstOrDefault(t => t.Id == id);
    return ticket is null ? Results.NotFound() : Results.Ok(ticket);
});

app.MapPatch("/api/tickets/{id:guid}", async (Guid id, UpdateTicketRequest request, TicketService service, CancellationToken cancellationToken) =>
{
    try
    {
        var ticket = await service.UpdateStatusAsync(id, request.Status, cancellationToken);
        return ticket is null ? Results.NotFound(new { error = "Ticket not found." }) : Results.Ok(ticket);
    }
    catch (ArgumentException ex) { return Results.BadRequest(new { error = ex.Message }); }
});

app.Run();
