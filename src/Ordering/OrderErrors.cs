using TicketFlow.SharedKernel.Errors;

namespace TicketFlow.Ordering.Domain;

public static class OrderErrors
{
    public static readonly Error TotalMustBePositive = new(
        "Order.InvalidTotal", "Order total must be greater than zero.", ErrorType.Validation);

    public static readonly Error CannotPayNonPendingOrder = new("Order.CannotPayNonPendingOrder",
        "Cannot pay an order that is not pending.", ErrorType.Validation);

    public static readonly Error PaymentDeadlinePassed = new("Order.PaymentDeadlinePassed",
        "Order has expired and can no longer be paid.", ErrorType.Validation);

    public static readonly Error CannotCancelPaidOrder = new("Order.CannotCancelPaidOrder",
        "A paid order cannot be cancelled.", ErrorType.Validation);

    public static readonly Error CannotCancelNonPendingOrder = new("Order.CannotCancelNonPendingOrder",
        "Only a pending order can be cancelled.", ErrorType.Validation);

    public static readonly Error CannotExpireNonPendingOrder = new("Order.CannotExpireNonPendingOrder",
        "Only a pending order can be expired.", ErrorType.Validation);

    public static readonly Error PaymentDeadlineNotPassed = new("Order.PaymentDeadlineNotPassed",
        "Payment deadline has not passed yet.", ErrorType.Validation);
}
