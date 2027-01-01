using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Ordering.Orders.Cancel;

public sealed record CancelOrderRequest(Guid OrderId);
