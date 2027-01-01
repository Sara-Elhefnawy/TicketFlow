using FluentValidation;

namespace TicketFlow.Reservations.Application.Features.Reservations.Commands.Hold;

public sealed class HoldReservationCommandValidator : AbstractValidator<HoldReservationCommand>
{
    public HoldReservationCommandValidator()
    {
        RuleFor(r => r.EventId).NotEmpty().WithMessage("The given event id cannot be empty")
            .WithErrorCode("Reservation.EventId");
        RuleFor(r => r.UserId).NotEmpty().WithMessage("The given user id cannot be empty")
            .WithErrorCode("Reservation.UserId");
        RuleFor(r => r.SeatIds).NotNull().WithMessage("SeatIds cannot be null").WithErrorCode("Reservation.SeatIds");
        RuleFor(r => r.SeatIds).NotEmpty().When(r => r.SeatIds.Count is not 0).WithMessage("Select at least one seat")
            .WithErrorCode("Reservation.NoSeatsSelected");
        RuleFor(r => r.SeatIds).Must(seatIds => seatIds is null || seatIds.Distinct().Count() == seatIds.Count)
            .WithMessage("Duplicate seats in request").WithErrorCode("Reservation.DuplicateSeats");
    }
}
