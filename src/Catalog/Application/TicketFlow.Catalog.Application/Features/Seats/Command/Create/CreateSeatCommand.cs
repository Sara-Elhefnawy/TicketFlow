namespace TicketFlow.Catalog.Application.Features.Seats.Command.Create;

public sealed record CreateSeatCommand(Guid VenueId, string Row, int Number, string Section);
