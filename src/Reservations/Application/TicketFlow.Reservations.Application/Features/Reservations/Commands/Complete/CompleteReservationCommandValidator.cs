using FluentValidation;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Complete;

public sealed class CompleteReservationCommandValidator : AbstractValidator<CompleteReservationCommand>
{
    public CompleteReservationCommandValidator()
    {
        RuleFor(r => r.ReservationId).NotEmpty().WithMessage("ReservationId cannot be empty").WithErrorCode("Reservation.Id");
    }
}
