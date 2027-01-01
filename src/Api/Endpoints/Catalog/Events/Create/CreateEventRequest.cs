using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Catalog.Events.Create;

public sealed record CreateEventRequest(
    string Title,
    string Description,
    Guid VenueId,
    DateTime StartsAtUtc);
