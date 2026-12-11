using FluentValidation;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Expire;

public sealed class ExpireReservationCommandValidator : AbstractValidator<ExpireReservationCommand>
{
    public ExpireReservationCommandValidator()
    {
        RuleFor(r => r.ReservationId).NotEmpty().WithMessage("Reservation Id cannot be empty").WithErrorCode("Reservation.Id");
    }
}
