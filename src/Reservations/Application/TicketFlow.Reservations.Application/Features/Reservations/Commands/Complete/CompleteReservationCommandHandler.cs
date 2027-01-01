using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TicketFlow.Reservations.Domain;
using TicketFlow.SharedKernel.Results;
using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Complete;

public sealed class CompleteReservationCommandHandler(IReservationDbContext dbContext, IValidator<CompleteReservationCommand> validator)
{
    public async Task<Result> Handle(CompleteReservationCommand request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
            return Result.BadRequest(new Error(validation.Errors[0].ErrorCode, validation.Errors[0].ErrorMessage, ErrorType.Validation));

        var reservation = await dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == request.ReservationId, ct);
        if (reservation is null)
            return ReservationErrors.ReservationNotFound;

        var result = reservation.Complete(DateTime.UtcNow);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(ct);

        return result;
    }
}
