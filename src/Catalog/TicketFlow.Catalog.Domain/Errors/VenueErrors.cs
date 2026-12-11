using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Domain.Errors;

public static class VenueErrors
{
    public static readonly Error InvalidName = new("Venue.Name", "Venue name must not be empty", ErrorType.Validation);
    public static readonly Error InvalidCity = new("Venue.City", "Venue city must not be empty", ErrorType.Validation);
    public static readonly Error InvalidAddress = new("Venue.Address", "Venue address must not be empty", ErrorType.Validation);
    public static readonly Error NotFound = new("Venue.Id", "Venue with this id was not found.", ErrorType.NotFound);
}
