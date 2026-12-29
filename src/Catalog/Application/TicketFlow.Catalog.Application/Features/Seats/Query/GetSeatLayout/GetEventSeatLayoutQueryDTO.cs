namespace TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;

public sealed record GetEventSeatLayoutQueryDTO(
    Guid EventId,
    Guid VenueId,
    IReadOnlyList<EventSeatLayoutSectionDto> Sections);

public sealed record EventSeatLayoutSectionDto(
    string Section,
    IReadOnlyList<EventSeatLayoutSeatDto> Seats);

public sealed record EventSeatLayoutSeatDto(
    Guid SeatId,
    string Row,
    int Number);
