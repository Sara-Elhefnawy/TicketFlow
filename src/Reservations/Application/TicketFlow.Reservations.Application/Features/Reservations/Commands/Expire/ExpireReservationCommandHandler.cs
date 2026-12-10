using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Domain;
using TicketFlow.SharedKernel.Results;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Expire;

public sealed class ExpireReservationCommandHandler(IReservationDbContext dbContext)
{
    public async Task<Result> Handle(ExpireReservationCommand request, CancellationToken ct)
    {
        var reservation = await dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == request.ReservationId, ct);
        if (reservation is null)
            return ReservationErrors.ReservationNotFound;

        var result = reservation.Expire(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);

        return result;
    }
}
