using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetById;

public sealed class GetEventByIdQueryValidator : AbstractValidator<GetEventByIdQuery>
{
    public GetEventByIdQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty().WithMessage("Event Id is required").WithErrorCode("Event.Id");
    }
}
