namespace TicketFlow.Catalog.Application.Features.Events.Command.Create;

public sealed record CreateEventCommand(string Title, string Description, Guid VenueId, DateTime StartsAtUtc);
