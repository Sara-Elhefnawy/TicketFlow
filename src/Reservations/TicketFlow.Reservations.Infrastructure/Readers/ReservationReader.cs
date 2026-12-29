using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Application;
using TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;
using TicketFlow.Reservations.Application.Readers;
using TicketFlow.Reservations.Domain.Enums;

namespace TicketFlow.Reservations.Infrastructure.Readers;

public sealed class ReservationReader(IReservationDbContext dbContext) : IReservationReader
{
    public async Task<List<GetUnavailableSeatsQueryDTO>> GetUnavailableSeatsAsync(Guid eventId, CancellationToken ct)
        => await dbContext.Reservations
            .Where(r => r.EventId == eventId
                        && (r.Status == ReservationStatus.Completed || (r.Status == ReservationStatus.Active && r.ExpiresAtUtc > DateTime.UtcNow)))
            .SelectMany(r => r.Seats,
                (reservation, seat) => new GetUnavailableSeatsQueryDTO(reservation.EventId, seat.SeatId))
            .ToListAsync(ct);
}
