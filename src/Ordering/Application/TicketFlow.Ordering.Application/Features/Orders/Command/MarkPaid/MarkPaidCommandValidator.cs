using FluentValidation;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.MarkPaid;

public sealed class MarkPaidCommandValidator : AbstractValidator<MarkPaidCommand>
{
    public MarkPaidCommandValidator()
    {
        RuleFor(c => c.OrderId).NotEmpty().WithMessage("Order Id is required").WithErrorCode("Order.Id");
    }
}
