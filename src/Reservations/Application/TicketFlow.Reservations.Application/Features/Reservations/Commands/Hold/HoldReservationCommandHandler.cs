using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Application.Exceptions;
using TicketFlow.Reservations.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;

public class HoldReservationCommandHandler(IReservationDbContext dbContext, IValidator<HoldReservationCommand> validator)
{
    public async Task<Result<Guid>> HandleAsync(HoldReservationCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result<Guid>.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var unavailableSeats = await dbContext.Reservations.SelectMany(r => r.Seats)
            .Where(s => s.IsActive && s.EventId == request.EventId && request.SeatIds.Contains(s.SeatId)).Select(s => s.SeatId).ToHashSetAsync(ct);

        var reservation = Reservation.Hold(request.UserId,  request.EventId, request.SeatIds,  unavailableSeats, DateTime.UtcNow);
        if (reservation.IsFailure)
            return reservation.Error!;

        dbContext.Reservations.Add(reservation.Value);

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (SeatAlreadyTakenException)
        {
            return ReservationErrors.SeatsUnavailable;
        }

        return Result<Guid>.Created(reservation.Value.Id);
    }
}
