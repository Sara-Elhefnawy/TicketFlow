using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;
using TicketFlow.Catalog.Application.Readers;
using TicketFlow.Catalog.Infrastructure.Persistence;

namespace TicketFlow.Catalog.Infrastructure.Readers;

public sealed class SeatReader(CatalogDbContext dbContext) : ISeatReader
{
    public async Task<GetEventSeatLayoutQueryDTO?> GetEventSeatLayoutAsync(Guid eventId, CancellationToken ct = default)
    {
        var layout = await dbContext.Events.AsNoTracking()
            .Where(e => e.Id == eventId)
            .Select(e => new
            {
                e.Id,
                e.VenueId,
                Seats = dbContext.Seats
                    .Where(s => s.VenueId == e.VenueId)
                    .OrderBy(s => s.Section).ThenBy(s => s.Row).ThenBy(s => s.Number)
                    .Select(s => new { s.Id, s.Section, s.Row, s.Number })
                    .ToList()
            })
            .FirstOrDefaultAsync(ct);

        if (layout is null)
            return null;

        var sections = layout.Seats
            .GroupBy(s => s.Section)
            .Select(g => new EventSeatLayoutSectionDto(
                g.Key,
                g.Select(s => new EventSeatLayoutSeatDto(s.Id, s.Row, s.Number)).ToArray()))
            .ToArray();

        return new GetEventSeatLayoutQueryDTO(layout.Id, layout.VenueId, sections);
    }
}
