using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Events.Query.GetAll;

public sealed class GetAllEventsQueryValidator : AbstractValidator<GetAllEventsQuery>
{
    public GetAllEventsQueryValidator()
    {
        RuleFor(query => query.PageNumber).GreaterThan(0).When(query => query.PageNumber.HasValue)
            .WithMessage("Page number must be greater than 0.").WithErrorCode("INVALID_PAGE_NUMBER");

        RuleFor(query => query.PageSize).GreaterThan(0).When(query => query.PageSize.HasValue)
            .WithMessage("Page size must be greater than 0.").WithErrorCode("INVALID_PAGE_SIZE");

        RuleFor(q => q.PageSize).LessThanOrEqualTo(GetAllEventsQuery.MaxPageSize).When(q => q.PageSize.HasValue)
            .WithMessage("Page size cannot exceed 50.").WithErrorCode("INVALID_PAGE_SIZE");

        RuleFor(q => q.Status).IsInEnum().When(q => q.Status.HasValue).WithMessage("Invalid event status.")
            .WithErrorCode("INVALID_STATUS");
    }
}
