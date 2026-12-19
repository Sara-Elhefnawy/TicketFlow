using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Abstractions;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Infrastructure.Readers;

public sealed class EventReader(CatalogDbContext dbContext) : IEventReader
{
    public async Task<PagedResult<GetAllEventsQueryDTO>> GetAllEventsAsync(GetAllEventsQuery query,
        CancellationToken ct = default)
    {
        // Inner join once, at the start. Every event has a venue, so no null fallback is needed.
        var events =
            from e in dbContext.Events.AsNoTracking()
            join v in dbContext.Venues.AsNoTracking() on e.VenueId equals v.Id
            select new { Event = e, VenueName = v.Name };

        if (!string.IsNullOrWhiteSpace(query.Title))
            events = events.Where(x => EF.Functions.ILike(x.Event.Title, $"%{query.Title.Trim()}%"));

        if (query.VenueId is { } venueId)
            events = events.Where(x => x.Event.VenueId == venueId);

        if (query.Status is { } status)
            events = events.Where(x => x.Event.Status == status);
        else
            events = events.Where(x => x.Event.Status != EventStatus.Draft);

        if (query.StartDate is { } date)
        {
            // Range instead of .Date: it stays index-friendly, and Npgsql requires Kind=Utc for timestamptz.
            var from = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            var to = from.AddDays(1);
            events = events.Where(x => x.Event.StartsAtUtc >= from && x.Event.StartsAtUtc < to);
        }

        // Count BEFORE skip/take, using the same filters, otherwise total pages would be wrong.
        var total = await events.CountAsync(ct);

        // Id as tie-breaker so two events at the same time never swap places between pages.
        var ordered = query.SortDescending == true
            ? events.OrderByDescending(x => x.Event.StartsAtUtc).ThenByDescending(x => x.Event.Id)
            : events.OrderBy(x => x.Event.StartsAtUtc).ThenBy(x => x.Event.Id);

        var items = await ordered
            .Skip((query.EffectivePageNumber - 1) * query.EffectivePageSize)
            .Take(query.EffectivePageSize)
            .Select(x => new GetAllEventsQueryDTO(
                x.Event.Id,
                x.Event.Title,
                x.Event.Description,
                x.Event.StartsAtUtc,
                x.VenueName,
                x.Event.Status,
                x.Event.Prices.Select(p => new EventPriceDto(p.Section, p.Price.Amount, p.Price.Currency)).ToList()))
            .ToListAsync(ct);

        return new PagedResult<GetAllEventsQueryDTO>(items, total, query.EffectivePageNumber, query.EffectivePageSize);
    }
}
