namespace TicketFlow.Reservations.Domain;

public sealed class ReservationSeat
{
    public Guid ReservationId { get; private set; }
    public Guid EventId { get; private set; }   // denormalized ON PURPOSE: the unique index needs it on this row
    public Guid SeatId { get; private set; }
    // true = held or sold. false = the seat is free again.
    public bool IsActive { get; private set; }

    private ReservationSeat() { }

    internal static ReservationSeat Create(Guid reservationId, Guid eventId, Guid seatId) =>
        new() { ReservationId = reservationId, EventId = eventId, SeatId = seatId, IsActive = true };

    internal void Release() => IsActive = false;
}
