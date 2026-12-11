using FluentValidation;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;

public sealed class HoldReservationCommandValidator : AbstractValidator<HoldReservationCommand>
{
    public HoldReservationCommandValidator()
    {
        RuleFor(r => r.EventId).NotEmpty().WithMessage("The given event id cannot be empty").WithErrorCode("Reservation.EventId");
        RuleFor(r => r.UserId).NotEmpty().WithMessage("The given user id cannot be empty").WithErrorCode("Reservation.UserId");
        RuleFor(r => r.SeatIds).NotNull().WithMessage("SeatIds cannot be null").WithErrorCode("Reservation.SeatIds");
    }
}
