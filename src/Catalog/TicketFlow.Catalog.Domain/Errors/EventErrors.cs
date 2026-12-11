using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Domain.Errors;

public static class EventErrors
{
    public static readonly Error NotFound = new("Event.Id", "Event with this id was not found.", ErrorType.NotFound);
    public static readonly Error InvalidTitle = new("Event.Title", "Title must have value", ErrorType.Validation);
    public static readonly Error InvalidDescription = new("Event.Description", "Description must have value", ErrorType.Validation);
    public static readonly Error InvalidVenueId = new("Event.Venue.Id", "Venue Id must have value", ErrorType.Validation);
    public static readonly Error InvalidStartDate = new("Event.StartsAtUtc", "Start date must be in the future", ErrorType.Validation);
    public static readonly Error InvalidPriceList = new("Event.PriceList", "Price List must have at least 1 value", ErrorType.Validation);

    public static readonly Error StatusMustBeDraft = new("Event.Status.Draft", "Status must be Draft when creating or publishing an Event", ErrorType.Conflict);
    public static readonly Error InvalidStatus = new("Event.Status", "A finished or already cancelled event cannot be cancelled", ErrorType.Conflict);
    public static readonly Error CannotFinish = new("Event.Status.Finish", "Only an on-sale event whose start date has passed can be finished", ErrorType.Conflict);
}
