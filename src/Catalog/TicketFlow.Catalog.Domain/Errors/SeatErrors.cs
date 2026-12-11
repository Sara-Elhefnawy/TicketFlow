using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Domain.Errors;

public static class SeatErrors
{
    public static readonly Error InvalidVenueId = new("Seat.VenueId", "Venue Id must have value", ErrorType.Validation);
    public static readonly Error InvalidRow = new("Seat.Row", "Seat row must not be empty and cannot exceed 16 characters", ErrorType.Validation);
    public static readonly Error InvalidSection = new("Seat.Section", "Section must not be empty", ErrorType.Validation);
    public static readonly Error SeatAlreadyExists = new("Seat.AlreadyExists", "A seat already exists for this venue, row and number.", ErrorType.Conflict);
}
