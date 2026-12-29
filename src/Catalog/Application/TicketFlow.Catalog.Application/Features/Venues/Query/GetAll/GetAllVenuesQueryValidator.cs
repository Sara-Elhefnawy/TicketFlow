using FluentValidation;

namespace TicketFlow.Catalog.Application.Features.Venues.Query.GetAll;

public sealed class GetAllVenuesQueryValidator : AbstractValidator<GetAllVenuesQuery>
{
    public GetAllVenuesQueryValidator()
    {
        RuleFor(query => query.PageNumber).GreaterThan(0).When(query => query.PageNumber.HasValue)
            .WithMessage("Page number must be greater than 0.").WithErrorCode("INVALID_PAGE_NUMBER");

        RuleFor(query => query.PageSize).GreaterThan(0).When(query => query.PageSize.HasValue)
            .WithMessage("Page size must be greater than 0.").WithErrorCode("INVALID_PAGE_SIZE");

        RuleFor(q => q.PageSize).LessThanOrEqualTo(GetAllVenuesQuery.MaxPageSize).When(q => q.PageSize.HasValue)
            .WithMessage("Page size cannot exceed 50.").WithErrorCode("INVALID_PAGE_SIZE");
    }
}
