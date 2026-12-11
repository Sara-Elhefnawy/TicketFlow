using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Domain.Errors;
using TicketFlow.Catalog.Domain.Events;
using TicketFlow.SharedKernel;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.ValueObjects;

namespace TicketFlow.Catalog.Domain;

public sealed class Event : AggregateRoot<Guid>
{
    public const int TitleMaxLength = 100;
    public const int DescriptionMaxLength = 255;

    private readonly List<EventPrice> _prices = [];

    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public Guid VenueId { get; private set; }
    public DateTime StartsAtUtc { get; private set; }
    public EventStatus Status { get; private set; }
    public IReadOnlyList<EventPrice> Prices => _prices;

    // The only place that decides when two sections are "the same", so replace and lookup can never disagree.
    // "vip " and "VIP" count as the same section.
    private static bool SameSection(string a, string b) =>
        string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);

    private Event() {}

    public static Result<Event> Create(string title, string description, Guid venueId, DateTime startsAtUtc, DateTime nowUtc)
    {
        if (startsAtUtc <= nowUtc)
            return EventErrors.InvalidStartDate;

        if (string.IsNullOrWhiteSpace(title))
            return EventErrors.InvalidTitle;
        if (title.Length > TitleMaxLength)
            return EventErrors.InvalidTitle;

        if (string.IsNullOrWhiteSpace(description))
            return EventErrors.InvalidDescription;
        if (description.Length > DescriptionMaxLength)
            return EventErrors.InvalidDescription;

        if (venueId == Guid.Empty)
            return EventErrors.InvalidVenueId;

        var events = new Event
        {
            Id = Guid.NewGuid(),
            Title =  title,
            Description = description,
            VenueId = venueId,
            Status = EventStatus.Draft,
            StartsAtUtc = startsAtUtc
        };

        return events;
    }

    public Result SetPrice(string section, Money money)
    {
        if (Status != EventStatus.Draft)
            return EventErrors.StatusMustBeDraft;

        if (money.Amount <= 0)
            return EventPriceErrors.InvalidPrice;

        // Build the new price BEFORE touching the list, so an invalid section can never wipe out an existing valid price.
        var result = EventPrice.Create(Id, section, money);
        if (result.IsFailure)
            return result;

        // One price per section: replace the old one if it exists.
        _prices.RemoveAll(p => SameSection(p.Section, section));
        _prices.Add(result.Value);

        return Result.Ok();
    }

    public Result Publish(DateTime nowUtc)
    {
        if (Status != EventStatus.Draft)
            return EventErrors.StatusMustBeDraft;

        if (Prices.Count == 0)
            return EventErrors.InvalidPriceList;

        if (StartsAtUtc <= nowUtc)
            return EventErrors.InvalidStartDate;

        Status = EventStatus.OnSale;

        Raise(new EventPublished(Id, VenueId));

        return Result.Ok();
    }

    public Result Cancel()
    {
        if (Status is EventStatus.Finished or EventStatus.Cancelled)
            return EventErrors.InvalidStatus;

        Status = EventStatus.Cancelled;

        Raise(new EventCancelled(Id, VenueId));

        return Result.Ok();
    }

    public Result Finish(DateTime nowUtc)
    {
        if (Status != EventStatus.OnSale)
            return EventErrors.CannotFinish;

        if (StartsAtUtc > nowUtc)
            return EventErrors.CannotFinish;

        Status = EventStatus.Finished;
        Raise(new EventFinished(Id, VenueId));

        return Result.Ok();
    }

    public Result<Money> GetPrice(string section)
    {
        if (string.IsNullOrWhiteSpace(section))
            return EventPriceErrors.InvalidSection;

        var found = _prices.FirstOrDefault(p => SameSection(p.Section, section));
        if (found is null)
            return EventPriceErrors.PriceNotFound;

        return found.Price;
    }
}
