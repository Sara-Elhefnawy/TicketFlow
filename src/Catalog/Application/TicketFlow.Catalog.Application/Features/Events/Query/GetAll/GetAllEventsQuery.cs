using TicketFlow.Catalog.Domain.Enums;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetAll;

public sealed record GetAllEventsQuery(
    int? PageNumber,
    int? PageSize,
    string? Title,
    bool? SortDescending,
    DateTime? StartDate,
    Guid? VenueId,
    EventStatus? Status)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    // Defaults live in ONE place, so the handler and the reader can never disagree about them.
    public int EffectivePageNumber => PageNumber ?? 1;
    public int EffectivePageSize => PageSize ?? DefaultPageSize;
}
