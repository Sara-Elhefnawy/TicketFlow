namespace TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;

public sealed record GetAllVenuesQuery(
    int? PageNumber,
    int? PageSize,
    string? Name,
    string? City,
    string? Address)
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 50;

    // Defaults live in ONE place, so the handler and the reader can never disagree about them.
    public int EffectivePageNumber => PageNumber ?? 1;
    public int EffectivePageSize => PageSize ?? DefaultPageSize;
}
