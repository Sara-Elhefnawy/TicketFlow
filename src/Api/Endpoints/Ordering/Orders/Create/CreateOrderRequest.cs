using FastEndpoints;

namespace TicketFlow.Api.Endpoints.Ordering.Orders.Create;

public sealed record CreateOrderRequest(Guid ReservationId);
