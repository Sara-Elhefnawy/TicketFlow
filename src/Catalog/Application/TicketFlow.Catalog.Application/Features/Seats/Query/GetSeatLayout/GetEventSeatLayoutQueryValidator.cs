using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Seats.Query.GetSeatLayout;

public sealed class GetEventSeatLayoutQueryValidator : AbstractValidator<GetEventSeatLayoutQuery>
{
    public GetEventSeatLayoutQueryValidator()
    {
        RuleFor(query => query.EventId).NotEmpty().WithMessage("Event Id is required").WithErrorCode("EventSeat.EventId");
    }
}
