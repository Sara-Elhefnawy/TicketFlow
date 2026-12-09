using FluentValidation;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Expire;

public sealed class ExpireOrderCommandValidator : AbstractValidator<ExpireOrderCommand>
{
    public ExpireOrderCommandValidator()
    {
        RuleFor(c => c.OrderId).NotEmpty().WithMessage("Order Id is required").WithErrorCode("Order.Id");
    }
}
