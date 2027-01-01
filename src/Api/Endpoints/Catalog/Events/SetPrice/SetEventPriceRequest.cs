namespace TicketFlow.Api.Endpoints.Catalog.Events.SetPrice;

public sealed record SetEventPriceRequest(
    Guid EventId,
    string Section,
    decimal Amount,
    string Currency);
