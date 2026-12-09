using FluentValidation;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;

public sealed class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(c => c.OrderId).NotEmpty().WithMessage("Order Id is required").WithErrorCode("Order.Id");
    }
}
