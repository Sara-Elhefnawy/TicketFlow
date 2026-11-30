using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Domain;

public sealed class EventPrice
{
    public Guid EventId { get; private set; }
    public string Section { get; private set; } = default!;
    public Money Price { get; private set; } = default!;

    private EventPrice() { }

    internal static Result<EventPrice> Create(Guid eventId, string section, Money price)
    {
        if (string.IsNullOrWhiteSpace(section))
            return EventPriceErrors.InvalidSection;

        var eventPrice = new EventPrice { EventId = eventId, Section = section.Trim(), Price = price };

        return eventPrice;
    }
}
