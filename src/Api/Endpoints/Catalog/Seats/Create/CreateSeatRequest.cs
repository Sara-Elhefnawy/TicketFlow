namespace TicketFlow.Api.Endpoints.Catalog.Seats.Create;

public sealed record CreateSeatRequest(Guid VenueId, string Row, int Number, string Section);
