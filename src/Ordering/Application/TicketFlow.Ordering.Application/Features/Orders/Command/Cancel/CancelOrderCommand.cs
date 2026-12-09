using TicketFlow.Ordering.Domain.Enums;

namespace TicketFlow.Ordering.Application.Features.Orders.Command.Cancel;

public sealed record CancelOrderCommand(Guid OrderId);
