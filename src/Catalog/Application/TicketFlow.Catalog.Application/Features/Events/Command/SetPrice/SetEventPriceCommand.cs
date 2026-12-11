namespace TicketFlow.Catalog.Application.Features.Events.Command.SetPrice;

public sealed record SetEventPriceCommand(Guid EventId, string Section, decimal Amount, string Currency);
