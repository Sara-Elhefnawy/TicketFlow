using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Catalog.Events.GetAll;

public sealed record GetAllEventsRequest(
    [property: QueryParam] int? PageNumber,
    [property: QueryParam] int? PageSize,
    [property: QueryParam] string? Title,
    [property: QueryParam] bool? SortDescending,
    [property: QueryParam] DateTime? StartDate,
    [property: QueryParam] Guid? VenueId,
    [property: QueryParam] string? Status);
