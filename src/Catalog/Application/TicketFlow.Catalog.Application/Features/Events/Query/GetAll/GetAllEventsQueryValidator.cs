using FluentValidation;
using TicketFlow.Catalog.Domain.Enums;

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
            .WithMessage($"Page size cannot exceed {GetAllEventsQuery.MaxPageSize}.")
            .WithErrorCode("INVALID_PAGE_SIZE");

        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .Must(s => Enum.TryParse(s, ignoreCase: true, out EventStatus v) && Enum.IsDefined(v))
            .WithMessage("'{PropertyValue}' is not a valid event status.").WithErrorCode("INVALID_STATUS")
            .Must(s => Enum.Parse<EventStatus>(s!, ignoreCase: true) != EventStatus.Draft)
            .WithMessage("Draft events cannot be listed.").WithErrorCode("DRAFT_NOT_ALLOWED")
            .When(x => !string.IsNullOrWhiteSpace(x.Status));
    }
}
