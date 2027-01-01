using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Catalog.Venues.GetAll;

public sealed record ListVenuesRequest(
    [property: QueryParam] int? PageNumber,
    [property: QueryParam] int? PageSize,
    [property: QueryParam] string? Name,
    [property: QueryParam] string? City,
    [property: QueryParam] string? Address);
