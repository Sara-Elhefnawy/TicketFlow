using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Catalog.Domain.Errors;

public static class EventPriceErrors
{
    public static readonly Error InvalidSection = new("EventPrice.Section", "Section must not be empty", ErrorType.Validation);
    public static readonly Error InvalidPrice = new("EventPrice.Invalid", "Price must be greater than zero", ErrorType.Validation);
    public static readonly Error PriceNotFound = new("EventPrice.NotFound", "Price is not found", ErrorType.NotFound);
}
