using FluentValidation;

namespace TicketFlow.Reservations.Application.Features.Reservations.Query.GetUnavailableSeats;

public sealed class GetUnavailableSeatsQueryValidator : AbstractValidator<GetUnavailableSeatsQuery>
{
    public GetUnavailableSeatsQueryValidator()
    {
        RuleFor(query => query.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Reservation.UnavailableSeats.EventId");
    }
}
