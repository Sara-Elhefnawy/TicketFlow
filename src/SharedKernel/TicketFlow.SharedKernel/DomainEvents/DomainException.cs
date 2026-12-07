namespace TicketFlow.SharedKernel.DomainEvents;

public class DomainException(string message) : Exception(message);
