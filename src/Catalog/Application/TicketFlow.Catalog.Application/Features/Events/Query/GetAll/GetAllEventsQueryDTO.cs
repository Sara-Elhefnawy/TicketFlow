using TicketFlow.Catalog.Domain.Enums;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetAll;

public sealed record GetAllEventsQueryDTO(
    Guid Id,
    string Title,
    string Description,
    DateTime StartDate,
    string VenueName,
    EventStatus Status,
    IReadOnlyList<EventPriceDto> Price
    );
