using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Domain.Errors;

public static class SeatErrors
{
    public static readonly Error InvalidVenueId = new("Seat.VenueId", "Venue Id must have value", ErrorType.Validation);
    public static readonly Error InvalidSection = new("Seat.Section", "Section must not be empty", ErrorType.Validation);
}
