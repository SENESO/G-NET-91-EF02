# G-NET-91-EF02 — EF Core Session 02

Route Academy G-NET-91, session 2: an EventHub model built Code First, with the relationships configured through the fluent API.

## What is in it

- `Models/Event.cs`, `Models/Organizer.cs`, `Models/OrganizerProfile.cs`, `Models/Attendee.cs`, `Models/Badge.cs` — the entities
- `Data/Configurations/*.cs` — fluent configurations for the relationships, keys and constraints
- `Data/EventHubContext.cs` — the `DbContext`, configured for SQL Server in `OnConfiguring`
- `Program.cs` — creates the `EventHub` database if it does not exist and seeds organizers, events, attendees and badges

## Run it

The context points at `Server=.;Database=EventHub;Trusted_Connection=True` (Windows authentication). Change that connection string in `Data/EventHubContext.cs` to match your SQL Server instance, then:

```bash
dotnet run
```

The database is created with `EnsureCreated`, so no migrations are needed.
