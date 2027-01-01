using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Events.Query.GetAll;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Domain;
using TicketFlow.Catalog.Domain.Enums;
using TicketFlow.Catalog.Infrastructure.Persistence;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Infrastructure.Readers;

public sealed class EventReader(CatalogDbContext dbContext) : IEventReader
{
    public async Task<PagedResult<GetAllEventsQueryDTO>> GetAllEventsAsync(GetAllEventsQuery query,
        CancellationToken ct = default)
    {
        var events = dbContext.Events.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Title))
            events = events.Where(e => EF.Functions.ILike(e.Title, $"%{query.Title.Trim()}%"));

        if (query.VenueId is { } venueId)
            events = events.Where(x => x.VenueId == venueId);

        // drafts are always hidden from this list
        events = events.Where(x => x.Status != EventStatus.Draft);
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = Enum.Parse<EventStatus>(query.Status, ignoreCase: true);
            events = events.Where(x => x.Status == status);
        }

        if (query.StartDate is { } date)
        {
            // Range instead of .Date: it stays index-friendly, and Npgsql requires Kind=Utc for timestamptz.
            var from = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
            var to = from.AddDays(1);
            events = events.Where(x => x.StartsAtUtc >= from && x.StartsAtUtc < to);
        }

        // Count BEFORE skip/take, using the same filters, otherwise total pages would be wrong.
        var total = await events.CountAsync(ct);

        // Id as tie-breaker so two events at the same time never swap places between pages.
        var ordered = query.SortDescending == true
            ? events.OrderByDescending(x => x.StartsAtUtc).ThenByDescending(x => x.Id)
            : events.OrderBy(x => x.StartsAtUtc).ThenBy(x => x.Id);

        var page = ordered
            .Skip((query.EffectivePageNumber - 1) * query.EffectivePageSize)
            .Take(query.EffectivePageSize);

        var result = await ProjectToDto(page).ToListAsync(ct);

        return new PagedResult<GetAllEventsQueryDTO>(result, total, query.EffectivePageNumber, query.EffectivePageSize);
    }

    public async Task<GetAllEventsQueryDTO?> GetEventByIdAsync(Guid id, CancellationToken ct = default)
    {
        var events = dbContext.Events.AsNoTracking().Where(e => e.Id == id);

        return await ProjectToDto(events).FirstOrDefaultAsync(ct);
    }

    private IQueryable<GetAllEventsQueryDTO> ProjectToDto(IQueryable<Event> events)
    {
        return events.Select(e => new GetAllEventsQueryDTO(
            e.Id,
            e.Title,
            e.Description,
            e.StartsAtUtc,
            dbContext.Venues.Where(v => v.Id == e.VenueId).Select(v => v.Name).FirstOrDefault() ?? string.Empty,
            e.Status,
            e.Prices.Select(p => new EventPriceDto(p.Section, p.Price.Amount, p.Price.Currency)).ToList()));
    }
}
