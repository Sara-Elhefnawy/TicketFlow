using Microsoft.EntityFrameworkCore;
using TicketFlow.Catalog.Application;
using TicketFlow.Catalog.Application.Abstractions;
using TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Catalog.Infrastructure.Readers;

public sealed class VenueReader(ICatalogDbContext dbContext) : IVenueReader
{
    public async Task<PagedResult<GetAllVenuesQueryDTO>> GetAllVenuesAsync(GetAllVenuesQuery query,
        CancellationToken ct = default)
    {
        var venue = dbContext.Venues.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Name))
            venue = venue.Where(v => EF.Functions.ILike(v.Name, $"%{query.Name.Trim()}%"));

        if (!string.IsNullOrWhiteSpace(query.City))
            venue = venue.Where(v => EF.Functions.ILike(v.City, $"%{query.City.Trim()}%"));

        if (!string.IsNullOrWhiteSpace(query.Address))
            venue = venue.Where(v => EF.Functions.ILike(v.Address, $"%{query.Address.Trim()}%"));

        // Count BEFORE skip/take, using the same filters, otherwise total pages would be wrong.
        var total = await venue.CountAsync(ct);

        var venues = venue.Skip((query.EffectivePageNumber - 1) * query.EffectivePageSize).Take(query.EffectivePageSize);

        var items = await venues.Select(v => new GetAllVenuesQueryDTO(v.Id, v.Name, v.City, v.Address)).ToListAsync(ct);

        return new PagedResult<GetAllVenuesQueryDTO>(items, total, query.EffectivePageNumber, query.EffectivePageSize);
    }
}
