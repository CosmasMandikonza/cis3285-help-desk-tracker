# Help Desk Ticket Tracker

A small C#/.NET 10 web application for creating and managing fictional IT support tickets. It is a learning project and does not connect to any live college systems or contain real tickets.

## Run

Install the .NET 10 SDK, then from the repository root:

```sh
dotnet run --project src/HelpDeskTracker --urls http://localhost:5080
```

Open http://localhost:5080. Create a ticket, change its status, filter by status, and restart the application to verify persistence. Data is saved as JSON in `src/HelpDeskTracker/data/tickets.json` by default.

## Design

- `Ticket` represents the model.
- `TicketService` validates requests and applies business rules.
- `ITicketRepository` specifies the storage operations.
- `JsonTicketRepository` implements storage and asynchronous file access.
- `Program.cs` configures dependency injection and HTTP routes; the browser uses those routes.

The project demonstrates constructor injection, single responsibility, `async`/`await`, an interface, and JSON persistence, with a small web interface. This is an AI-assisted implementation; review the code and design before submitting it.

## Tests

```sh
dotnet run --project tests/HelpDeskTracker.Tests
```

The test harness uses a temporary JSON file and checks validation, status changes, persistence, and missing-ticket handling; it needs no third-party test package.
